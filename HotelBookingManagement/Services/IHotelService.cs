using HotelBookingManagement.Models;
using HotelBookingManagement.ViewModels;

namespace HotelBookingManagement.Services
{
    // Finding hotels for the public site
    public interface IHotelService
    {
        // Hotels that match the search; with dates, only hotels that have a free room
        Task<List<Hotel>> SearchAsync(HotelSearchViewModel search);

        // The best hotels by stars, for the home page
        Task<List<Hotel>> GetTopRatedAsync(int count);

        // One hotel with its amenities and reviews, or null if the id does not exist
        Task<Hotel?> GetDetailsAsync(int id);

        // The room types of a hotel; with dates, only free ones, with the total price
        Task<List<RoomOfferViewModel>> GetRoomOffersAsync(int hotelId, HotelSearchViewModel search);


        // One free room of this type in this hotel for the stay, or null if all are taken
        Task<Room?> FindFreeRoomAsync(int hotelId, int roomTypeId, DateTime checkIn, DateTime checkOut, int guests);
    }
}