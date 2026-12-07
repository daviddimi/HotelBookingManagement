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
    }
}