using HotelBookingManagement.Models;

namespace HotelBookingManagement.Services
{
    // Managing room types in the admin area
    public interface IRoomTypeService
    {
        // All room types by name
        Task<List<RoomType>> GetAllAsync();

        // One room type, or null if the id does not exist
        Task<RoomType?> GetByIdAsync(int id);

        Task CreateAsync(RoomType roomType);

        // Returns false if the room type does not exist
        Task<bool> UpdateAsync(RoomType roomType);

        // Returns false if a room of this type has bookings
        Task<bool> DeleteAsync(int id);
    }
}