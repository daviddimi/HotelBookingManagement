using HotelBookingManagement.Data;
using HotelBookingManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingManagement.Services
{
    public class AmenityService : IAmenityService
    {
        private readonly ApplicationDbContext _context;

        public AmenityService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Amenity>> GetAllAsync()
        {
            return await _context.Amenities
                .AsNoTracking()
                .OrderBy(a => a.Name)
                .ToListAsync();
        }

        public async Task<Amenity?> GetByIdAsync(int id)
        {
            return await _context.Amenities
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task CreateAsync(Amenity amenity)
        {
            _context.Amenities.Add(amenity);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(Amenity amenity)
        {
            Amenity? existing = await _context.Amenities.FindAsync(amenity.Id);
            if (existing == null)
            {
                return false;
            }

            existing.Name = amenity.Name;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task DeleteAsync(int id)
        {
            Amenity? amenity = await _context.Amenities.FindAsync(id);
            if (amenity == null)
            {
                return;
            }

            // EF also removes the links between this amenity and the hotels
            _context.Amenities.Remove(amenity);
            await _context.SaveChangesAsync();
        }
    }
}