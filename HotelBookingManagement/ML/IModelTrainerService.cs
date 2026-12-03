namespace HotelBookingManagement.ML
{
    // What the trainer can do. Controllers depend on this interface, not on the class.
    public interface IModelTrainerService
    {
        // Reads HistoricalBookings from the DB, trains, tests, saves model.zip and metrics.json
        Task<ModelMetrics> TrainAsync();

        // Reads the last saved metrics, or null if the model was never trained
        ModelMetrics? GetLastMetrics();

        // True if MLModels/model.zip exists
        bool ModelExists();
    }
}