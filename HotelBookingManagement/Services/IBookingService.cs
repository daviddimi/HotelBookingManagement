using HotelBookingManagement.Models;
using HotelBookingManagement.ViewModels;

namespace HotelBookingManagement.Services
{
    // Booking rooms for logged-in users
    public interface IBookingService
    {
        // Fills the hotel name, room type and prices of the form; false if the hotel has no such room type
        Task<bool> FillDetailsAsync(BookingCreateViewModel model);

        // Books a free room and saves the payment; null if no room of this type is free any more
        Task<Booking?> CreateAsync(BookingCreateViewModel model, string userId);

        // One booking of this user with its hotel, room and payment; null if it is not theirs
        Task<Booking?> GetForUserAsync(int id, string userId);

        // All bookings of this user with their hotel and room, newest stay first
        Task<List<Booking>> GetAllForUserAsync(string userId);

        // Cancels the user's booking; false if it is not theirs or can no longer be cancelled
        Task<bool> CancelAsync(int id, string userId);
    }
}