using HotelBookingManagement.Models;
using HotelBookingManagement.ViewModels;

namespace HotelBookingManagement.Services
{
    // Makes a cancellation prediction and saves it in the history
    public interface IPredictionService
    {
        Task<PredictionHistory> PredictAsync(PredictionInputViewModel input, string userId);

        // False when MLModels/model.zip does not exist yet (the admin must train first)
        bool IsModelReady();


        // One saved prediction, or null if the id does not exist
        Task<PredictionHistory?> GetByIdAsync(int id);


        // The user's predictions, newest first
        Task<List<PredictionHistory>> GetForUserAsync(string userId);


        // All predictions with their users, newest first (for the admin)
        Task<List<PredictionHistory>> GetAllAsync();
    }
}