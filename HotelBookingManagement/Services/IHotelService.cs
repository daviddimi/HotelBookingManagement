using HotelBookingManagement.Models;
using HotelBookingManagement.ViewModels;

namespace HotelBookingManagement.Services
{
    // Finding hotels for the public site
    public interface IHotelService
    {
        // Hotels that match the search; with dates, only hotels that have a free room
        Task<List<Hotel>> SearchAsync(HotelSearchViewModel search);
    }
}