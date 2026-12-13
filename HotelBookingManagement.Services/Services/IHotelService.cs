using HotelBookingManagement.Models;
using HotelBookingManagement.ViewModels;

namespace HotelBookingManagement.Services
{
    // Finding hotels for the public site and managing them in the admin area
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

        // Admin: all hotels by name
        Task<List<Hotel>> GetAllAsync();

        // Admin: saves a new hotel with the ticked amenities
        Task CreateAsync(Hotel hotel, int[] amenityIds);

        // Admin: returns false if the hotel does not exist
        Task<bool> UpdateAsync(Hotel hotel, int[] amenityIds);

        // Admin: returns false if a room of the hotel has bookings
        Task<bool> DeleteAsync(int id);
    }
}