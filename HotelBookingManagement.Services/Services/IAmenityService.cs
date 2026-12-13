using HotelBookingManagement.Models;

namespace HotelBookingManagement.Services
{
    // Managing amenities in the admin area
    public interface IAmenityService
    {
        // All amenities by name
        Task<List<Amenity>> GetAllAsync();

        // One amenity, or null if the id does not exist
        Task<Amenity?> GetByIdAsync(int id);

        Task CreateAsync(Amenity amenity);

        // Returns false if the amenity does not exist
        Task<bool> UpdateAsync(Amenity amenity);

        Task DeleteAsync(int id);
    }
}