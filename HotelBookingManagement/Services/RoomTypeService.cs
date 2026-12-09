using HotelBookingManagement.Data;
using HotelBookingManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingManagement.Services
{
    public class RoomTypeService : IRoomTypeService
    {
        private readonly ApplicationDbContext _context;

        public RoomTypeService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<RoomType>> GetAllAsync()
        {
            return await _context.RoomTypes
                .AsNoTracking()
                .OrderBy(t => t.Name)
                .ToListAsync();
        }

        public async Task<RoomType?> GetByIdAsync(int id)
        {
            return await _context.RoomTypes
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task CreateAsync(RoomType roomType)
        {
            _context.RoomTypes.Add(roomType);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(RoomType roomType)
        {
            RoomType? existing = await _context.RoomTypes.FindAsync(roomType.Id);
            if (existing == null)
            {
                return false;
            }

            existing.Name = roomType.Name;
            existing.Capacity = roomType.Capacity;
            existing.BasePricePerNight = roomType.BasePricePerNight;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            RoomType? roomType = await _context.RoomTypes.FindAsync(id);
            if (roomType == null)
            {
                return true;
            }

            // Bookings are never deleted (Restrict), so a type with booked rooms must stay
            bool hasBookings = await _context.Bookings.AnyAsync(b => b.Room!.RoomTypeId == id);
            if (hasBookings)
            {
                return false;
            }

            // Its rooms are deleted with it (cascade)
            _context.RoomTypes.Remove(roomType);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}