using HotelBookingManagement.Data;
using HotelBookingManagement.ML;
using HotelBookingManagement.Models;
using HotelBookingManagement.ViewModels;
using Microsoft.Extensions.ML;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingManagement.Services
{
    public class PredictionService : IPredictionService
    {
        // Must match the name in Program.cs (AddPredictionEnginePool)
        private const string ModelName = "CancelModel";

        private readonly PredictionEnginePool<ModelInput, ModelOutput> _pool;
        private readonly ApplicationDbContext _context;
        private readonly IModelTrainerService _trainer;

        public PredictionService(PredictionEnginePool<ModelInput, ModelOutput> pool, ApplicationDbContext context, IModelTrainerService trainer)
        {
            _pool = pool;
            _context = context;
            _trainer = trainer;
        }

        public bool IsModelReady()
        {
            return _trainer.ModelExists();
        }


        public async Task<PredictionHistory?> GetByIdAsync(int id)
        {
            return await _context.PredictionHistories.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<PredictionHistory>> GetForUserAsync(string userId)
        {
            return await _context.PredictionHistories
                .AsNoTracking()
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.CreatedOn)
                .ToListAsync();
        }

        public async Task<List<PredictionHistory>> GetAllAsync()
        {
            return await _context.PredictionHistories
                .AsNoTracking()
                .Include(p => p.User)
                .OrderByDescending(p => p.CreatedOn)
                .ToListAsync();
        }

        public async Task<PredictionHistory> PredictAsync(PredictionInputViewModel input, string userId)
        {
            if (IsModelReady() == false)
            {
                throw new InvalidOperationException("The model is not trained yet.");
            }

            ModelInput modelInput = ToModelInput(input);
            ModelOutput output = _pool.Predict(ModelName, modelInput);

            PredictionHistory history = ToHistory(input, userId);
            history.PredictedCancel = output.PredictedCancel;
            history.Probability = output.Probability;

            _context.PredictionHistories.Add(history);
            await _context.SaveChangesAsync();

            return history;
        }

        // Same conversion as in ModelTrainerService, so the model sees the same format
        private static ModelInput ToModelInput(PredictionInputViewModel input)
        {
            ModelInput modelInput = new ModelInput();
            modelInput.HotelType = input.HotelType;
            modelInput.DepositType = input.DepositType;
            modelInput.MarketSegment = input.MarketSegment;
            modelInput.LeadTime = input.LeadTime;
            modelInput.StaysInWeekendNights = input.StaysInWeekendNights;
            modelInput.StaysInWeekNights = input.StaysInWeekNights;
            modelInput.Adults = input.Adults;
            modelInput.Children = input.Children;
            modelInput.PreviousCancellations = input.PreviousCancellations;
            modelInput.IsRepeatedGuest = input.IsRepeatedGuest ? 1f : 0f;
            modelInput.Adr = (float)input.Adr;
            modelInput.TotalOfSpecialRequests = input.TotalOfSpecialRequests;
            return modelInput;
        }

        // Copies the form values into a history row
        private static PredictionHistory ToHistory(PredictionInputViewModel input, string userId)
        {
            PredictionHistory history = new PredictionHistory();
            history.HotelType = input.HotelType;
            history.DepositType = input.DepositType;
            history.MarketSegment = input.MarketSegment;
            history.LeadTime = input.LeadTime;
            history.StaysInWeekendNights = input.StaysInWeekendNights;
            history.StaysInWeekNights = input.StaysInWeekNights;
            history.Adults = input.Adults;
            history.Children = input.Children;
            history.PreviousCancellations = input.PreviousCancellations;
            history.IsRepeatedGuest = input.IsRepeatedGuest;
            history.Adr = input.Adr;
            history.TotalOfSpecialRequests = input.TotalOfSpecialRequests;
            history.UserId = userId;
            history.CreatedOn = DateTime.UtcNow;
            return history;
        }
    }
}