using HotelBookingManagement.ViewModels;

namespace HotelBookingManagement.Services
{
    // Information about the registered users (for the admin)
    public interface IUserService
    {
        // All users with their roles and how many bookings and reviews they have
        Task<List<UserListItemViewModel>> GetAllAsync();
    }
}