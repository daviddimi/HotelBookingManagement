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
                // Hotels that have at least one free room for the stay
                IQueryable<int> freeHotelIds = FreeRooms(search.CheckIn.Value, search.CheckOut.Value, search.Guests)
                    .Select(r => r.HotelId);
                query = query.Where(h => freeHotelIds.Contains(h.Id));
            }

            return await query
                .OrderByDescending(h => h.Stars)
                .ThenBy(h => h.Name)
                .ToListAsync();
        }

        public async Task<List<Hotel>> GetTopRatedAsync(int count)
        {
            return await _context.Hotels
                .AsNoTracking()
                .OrderByDescending(h => h.Stars)
                .ThenBy(h => h.Name)
                .Take(count)
                .ToListAsync();
        }

        public async Task<Hotel?> GetDetailsAsync(int id)
        {
            return await _context.Hotels
                .AsNoTracking()
                .Include(h => h.Amenities)
                .Include(h => h.Reviews)
                    .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(h => h.Id == id);
        }

        public async Task<List<RoomOfferViewModel>> GetRoomOffersAsync(int hotelId, HotelSearchViewModel search)
        {
            IQueryable<Room> rooms = _context.Rooms.Where(r => r.IsAvailable);
            int nights = 0;

            if (search.CheckIn != null && search.CheckOut != null)
            {
                rooms = FreeRooms(search.CheckIn.Value, search.CheckOut.Value, search.Guests);
                nights = (search.CheckOut.Value.Date - search.CheckIn.Value.Date).Days;
            }

            List<Room> hotelRooms = await rooms
                .AsNoTracking()
                .Include(r => r.RoomType)
                .Where(r => r.HotelId == hotelId)
                .ToListAsync();

            // One offer per room type, cheapest first
            List<RoomOfferViewModel> offers = new List<RoomOfferViewModel>();
            foreach (IGrouping<int, Room> group in hotelRooms.GroupBy(r => r.RoomTypeId))
            {
                RoomType? roomType = group.First().RoomType;
                if (roomType == null)
                {
                    continue;
                }

                RoomOfferViewModel offer = new RoomOfferViewModel();
                offer.RoomTypeId = roomType.Id;
                offer.RoomTypeName = roomType.Name;
                offer.Capacity = roomType.Capacity;
                offer.PricePerNight = roomType.BasePricePerNight;
                offer.FreeRooms = group.Count();
                offer.Nights = nights;
                offer.TotalPrice = roomType.BasePricePerNight * nights;
                offers.Add(offer);
            }

            return offers.OrderBy(o => o.PricePerNight).ToList();
        }

        public async Task<Room?> FindFreeRoomAsync(int hotelId, int roomTypeId, DateTime checkIn, DateTime checkOut, int guests)
        {
            return await FreeRooms(checkIn, checkOut, guests)
                .AsNoTracking()
                .Include(r => r.RoomType)
                .Where(r => r.HotelId == hotelId && r.RoomTypeId == roomTypeId)
                .OrderBy(r => r.RoomNumber)
                .FirstOrDefaultAsync();
        }


        // Rooms that are active, big enough and have no active booking overlapping the stay.
        // Two stays overlap when each one starts before the other one ends.
        private IQueryable<Room> FreeRooms(DateTime checkIn, DateTime checkOut, int guests)
        {
            DateTime from = checkIn.Date;
            DateTime to = checkOut.Date;

            return _context.Rooms.Where(r =>
                r.IsAvailable
                && r.RoomType != null
                && r.RoomType.Capacity >= guests
                && r.Bookings.Any(b =>
                    b.Status != BookingStatus.Cancelled
                    && b.CheckIn < to
                    && from < b.CheckOut) == false);
        }
    }
}