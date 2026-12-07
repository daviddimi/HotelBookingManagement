using HotelBookingManagement.Models;
using HotelBookingManagement.ViewModels;

namespace HotelBookingManagement.Services
{
    // Guest reviews of hotels
    public interface IReviewService
    {
        // True if the user has booked this hotel (not cancelled) and has not reviewed it yet
        Task<bool> CanReviewAsync(int hotelId, string userId);

        // Saves the review and returns it with its author, ready to show
        Task<Review> CreateAsync(ReviewCreateViewModel model, string userId);
    }
}