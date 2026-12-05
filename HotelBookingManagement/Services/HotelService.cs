using HotelBookingManagement.Data;
using HotelBookingManagement.Models;
using HotelBookingManagement.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingManagement.Services
{
    public class HotelService : IHotelService
    {
        private readonly ApplicationDbContext _context;

        public HotelService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Hotel>> SearchAsync(HotelSearchViewModel search)
        {
            IQueryable<Hotel> query = _context.Hotels.AsNoTracking();

            if (string.IsNullOrWhiteSpace(search.City) == false)
            {
                string city = search.City.Trim();
                query = query.Where(h => h.City.Contains(city));
            }

            if (search.CheckIn != null && search.CheckOut != null)
            {
                DateTime checkIn = search.CheckIn.Value.Date;
                DateTime checkOut = search.CheckOut.Value.Date;
                int guests = search.Guests;

                // Keep hotels with at least one room that is big enough and has no
                // active booking overlapping the dates
                query = query.Where(h => h.Rooms.Any(r =>
                    r.IsAvailable
                    && r.RoomType != null
                    && r.RoomType.Capacity >= guests
                    && r.Bookings.Any(b =>
                        b.Status != BookingStatus.Cancelled
                        && b.CheckIn < checkOut
                        && checkIn < b.CheckOut) == false));
            }

            return await query
                .OrderByDescending(h => h.Stars)
                .ThenBy(h => h.Name)
                .ToListAsync();
        }
    }
}