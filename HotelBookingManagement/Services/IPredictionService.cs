using HotelBookingManagement.Models;
using HotelBookingManagement.ViewModels;

namespace HotelBookingManagement.Services
{
    // Makes a cancellation prediction and saves it in the history
    public interface IPredictionService
    {
        Task<PredictionHistory> PredictAsync(PredictionInputViewModel input, string userId);
    }
}