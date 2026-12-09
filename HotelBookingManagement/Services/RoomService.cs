using HotelBookingManagement.Data;
using HotelBookingManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingManagement.Services
{
    public class RoomService : IRoomService
    {
        private readonly ApplicationDbContext _context;

        public RoomService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Room>> GetAllAsync()
        {
            return await _context.Rooms
                .AsNoTracking()
                .Include(r => r.Hotel)
                .Include(r => r.RoomType)
                .OrderBy(r => r.Hotel!.Name)
                .ThenBy(r => r.RoomNumber)
                .ToListAsync();
        }

        public async Task<Room?> GetDetailsAsync(int id)
        {
            return await _context.Rooms
                .AsNoTracking()
                .Include(r => r.Hotel)
                .Include(r => r.RoomType)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task CreateAsync(Room room)
        {
            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(Room room)
        {
            Room? existing = await _context.Rooms.FindAsync(room.Id);
            if (existing == null)
            {
                return false;
            }

            existing.RoomNumber = room.RoomNumber;
            existing.Floor = room.Floor;
            existing.IsAvailable = room.IsAvailable;
            existing.HotelId = room.HotelId;
            existing.RoomTypeId = room.RoomTypeId;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Room? room = await _context.Rooms.FindAsync(id);
            if (room == null)
            {
                return true;
            }

            // Bookings are never deleted (Restrict), so a booked room must stay
            bool hasBookings = await _context.Bookings.AnyAsync(b => b.RoomId == id);
            if (hasBookings)
            {
                return false;
            }

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}