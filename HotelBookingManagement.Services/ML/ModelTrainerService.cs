using System.Text.Json;
using HotelBookingManagement.Data;
using HotelBookingManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Trainers;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingManagement.ML
{
    // Trains the cancellation model from the HistoricalBookings table
    public class ModelTrainerService : IModelTrainerService
    {
        private readonly ApplicationDbContext _context;
        private readonly string _modelFolder;
        private readonly string _modelPath;
        private readonly string _metricsPath;

        public ModelTrainerService(ApplicationDbContext context, IHostEnvironment environment)
        {
            _context = context;
            _modelFolder = Path.Combine(environment.ContentRootPath, "MLModels");
            _modelPath = Path.Combine(_modelFolder, "model.zip");
            _metricsPath = Path.Combine(_modelFolder, "metrics.json");
        }

        public async Task<ModelMetrics> TrainAsync()
        {
            // 1. Load the training data from the database
            List<HistoricalBooking> rows = await _context.HistoricalBookings
                .AsNoTracking()
                .ToListAsync();

            List<ModelInput> data = rows.Select(ToModelInput).ToList();

            // Fixed seed = same split and same result every time
            MLContext mlContext = new MLContext(seed: 42);
            IDataView allData = mlContext.Data.LoadFromEnumerable(data);

            // 2. Split: 80% to train, 20% to test
            DataOperationsCatalog.TrainTestData split = mlContext.Data.TrainTestSplit(allData, testFraction: 0.2, seed: 42);

            // 3. Build the pipeline
            IEstimator<ITransformer> pipeline = BuildPipeline(mlContext);

            // 4. Train on the train set
            ITransformer model = pipeline.Fit(split.TrainSet);

            // 5. Test on data the model has never seen
            IDataView testPredictions = model.Transform(split.TestSet);
            CalibratedBinaryClassificationMetrics result = mlContext.BinaryClassification.Evaluate(testPredictions);

            int testRows = mlContext.Data.CreateEnumerable<ModelInput>(split.TestSet, reuseRowObject: false).Count();

            ModelMetrics metrics = new ModelMetrics();
            metrics.Accuracy = result.Accuracy;
            metrics.F1Score = result.F1Score;
            metrics.Auc = result.AreaUnderRocCurve;
            metrics.Precision = result.PositivePrecision;
            metrics.Recall = result.PositiveRecall;
            metrics.TestRows = testRows;
            metrics.TrainRows = data.Count - testRows;
            metrics.TrainedOn = DateTime.Now;

            // 6. Save the model and the metrics to disk
            Directory.CreateDirectory(_modelFolder);
            mlContext.Model.Save(model, allData.Schema, _modelPath);

            string json = JsonSerializer.Serialize(metrics, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(_metricsPath, json);

            return metrics;
        }

        public ModelMetrics? GetLastMetrics()
        {
            if (File.Exists(_metricsPath) == false)
            {
                return null;
            }

            string json = File.ReadAllText(_metricsPath);
            return JsonSerializer.Deserialize<ModelMetrics>(json);
        }

        public bool ModelExists()
        {
            return File.Exists(_modelPath);
        }

        // Text -> 0/1 columns, join all features into one vector, scale to 0..1, then train
        private static IEstimator<ITransformer> BuildPipeline(MLContext mlContext)
        {
            // One thread = the same result on every retrain (more threads give slightly different numbers)
            SdcaLogisticRegressionBinaryTrainer.Options trainerOptions = new SdcaLogisticRegressionBinaryTrainer.Options();
            trainerOptions.LabelColumnName = "Label";
            trainerOptions.FeatureColumnName = "Features";
            trainerOptions.NumberOfThreads = 1;

            IEstimator<ITransformer> pipeline = mlContext.Transforms.Categorical.OneHotEncoding(new[]
                {
                    new InputOutputColumnPair("HotelTypeEncoded", nameof(ModelInput.HotelType)),
                    new InputOutputColumnPair("DepositTypeEncoded", nameof(ModelInput.DepositType)),
                    new InputOutputColumnPair("MarketSegmentEncoded", nameof(ModelInput.MarketSegment))
                })
                .Append(mlContext.Transforms.Concatenate("Features",
                    "HotelTypeEncoded",
                    "DepositTypeEncoded",
                    "MarketSegmentEncoded",
                    nameof(ModelInput.LeadTime),
                    nameof(ModelInput.StaysInWeekendNights),
                    nameof(ModelInput.StaysInWeekNights),
                    nameof(ModelInput.Adults),
                    nameof(ModelInput.Children),
                    nameof(ModelInput.PreviousCancellations),
                    nameof(ModelInput.IsRepeatedGuest),
                    nameof(ModelInput.Adr),
                    nameof(ModelInput.TotalOfSpecialRequests)))
                .Append(mlContext.Transforms.NormalizeMinMax("Features"))
                .Append(mlContext.BinaryClassification.Trainers.SdcaLogisticRegression(trainerOptions));
            return pipeline;
        }

        // Converts a database row into the shape ML.NET needs
        private static ModelInput ToModelInput(HistoricalBooking row)
        {
            ModelInput input = new ModelInput();
            input.HotelType = row.HotelType;
            input.DepositType = row.DepositType;
            input.MarketSegment = row.MarketSegment;
            input.LeadTime = row.LeadTime;
            input.StaysInWeekendNights = row.StaysInWeekendNights;
            input.StaysInWeekNights = row.StaysInWeekNights;
            input.Adults = row.Adults;
            input.Children = row.Children;
            input.PreviousCancellations = row.PreviousCancellations;
            input.IsRepeatedGuest = row.IsRepeatedGuest ? 1f : 0f;
            input.Adr = (float)row.Adr;
            input.TotalOfSpecialRequests = row.TotalOfSpecialRequests;
            input.IsCanceled = row.IsCanceled;
            return input;
        }
    }
}