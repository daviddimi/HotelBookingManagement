using HotelBookingManagement.Models;

namespace HotelBookingManagement.Services
{
    // Managing rooms in the admin area
    public interface IRoomService
    {
        // All rooms with their hotel and room type
        Task<List<Room>> GetAllAsync();

        // One room with its hotel and room type, or null if the id does not exist
        Task<Room?> GetDetailsAsync(int id);

        Task CreateAsync(Room room);

        // Returns false if the room does not exist
        Task<bool> UpdateAsync(Room room);

        // Returns false if the room has bookings
        Task<bool> DeleteAsync(int id);
    }
}