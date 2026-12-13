using HotelBookingManagement.Data;
using HotelBookingManagement.Models;
using HotelBookingManagement.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HotelBookingManagement.Services
{
    public class BookingService : IBookingService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHotelService _hotelService;
        private readonly IPredictionService _predictionService;
        private readonly ILogger<BookingService> _logger;

        public BookingService(ApplicationDbContext context, IHotelService hotelService,
            IPredictionService predictionService, ILogger<BookingService> logger)
        {
            _context = context;
            _hotelService = hotelService;
            _predictionService = predictionService;
            _logger = logger;
        }

        public async Task<bool> FillDetailsAsync(BookingCreateViewModel model)
        {
            // The hotel must really have rooms of this type
            Room? room = await _context.Rooms
                .AsNoTracking()
                .Include(r => r.Hotel)
                .Include(r => r.RoomType)
                .FirstOrDefaultAsync(r => r.HotelId == model.HotelId && r.RoomTypeId == model.RoomTypeId);

            if (room == null || room.Hotel == null || room.RoomType == null)
            {
                return false;
            }

            model.HotelName = room.Hotel.Name;
            model.RoomTypeName = room.RoomType.Name;
            model.Capacity = room.RoomType.Capacity;
            model.PricePerNight = room.RoomType.BasePricePerNight;
            model.Nights = 0;
            model.TotalPrice = 0;

            if (model.CheckIn != null && model.CheckOut != null && model.CheckOut.Value.Date > model.CheckIn.Value.Date)
            {
                model.Nights = (model.CheckOut.Value.Date - model.CheckIn.Value.Date).Days;
                model.TotalPrice = model.PricePerNight * model.Nights;
            }

            return true;
        }

        public async Task<Booking?> CreateAsync(BookingCreateViewModel model, string userId)
        {
            if (model.CheckIn == null || model.CheckOut == null)
            {
                return null;
            }

            DateTime checkIn = model.CheckIn.Value.Date;
            DateTime checkOut = model.CheckOut.Value.Date;
            int guests = model.Adults + model.Children;

            Room? room = await _hotelService.FindFreeRoomAsync(model.HotelId, model.RoomTypeId, checkIn, checkOut, guests);
            if (room == null || room.RoomType == null)
            {
                return null;
            }

            // The price comes from the database, never from the form
            int nights = (checkOut - checkIn).Days;

            Booking booking = new Booking();
            booking.CheckIn = checkIn;
            booking.CheckOut = checkOut;
            booking.Adults = model.Adults;
            booking.Children = model.Children;
            booking.SpecialRequests = model.SpecialRequests;
            booking.TotalPrice = room.RoomType.BasePricePerNight * nights;
            booking.Status = BookingStatus.Confirmed;
            booking.UserId = userId;
            booking.RoomId = room.Id;

            Payment payment = new Payment();
            payment.Amount = booking.TotalPrice;
            payment.Method = model.PaymentMethod;
            payment.PaidOn = DateTime.UtcNow;
            booking.Payment = payment;

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            // The hotel gets a cancellation risk for every new booking; the guest never sees it.
            // The booking is already saved, so a problem with the model must not stop it.
            try
            {
                await _predictionService.PredictForBookingAsync(booking.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Could not predict the cancellation risk of booking {BookingId}", booking.Id);
            }

            return booking;
        }
        
        public async Task<Booking?> GetForUserAsync(int id, string userId)
        {
            return await _context.Bookings
                .AsNoTracking()
                .Include(b => b.Room)
                    .ThenInclude(r => r.Hotel)
                .Include(b => b.Room)
                    .ThenInclude(r => r.RoomType)
                .Include(b => b.Payment)
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);
        }


        public async Task<List<Booking>> GetAllForUserAsync(string userId)
        {
            return await _context.Bookings
                .AsNoTracking()
                .Include(b => b.Room)
                    .ThenInclude(r => r.Hotel)
                .Include(b => b.Room)
                    .ThenInclude(r => r.RoomType)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CheckIn)
                .ToListAsync();
        }

        public async Task<bool> CancelAsync(int id, string userId)
        {
            Booking? booking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

            return await CancelBookingAsync(booking);
        }

        public async Task<List<Booking>> GetAllAsync()
        {
            return await _context.Bookings
                .AsNoTracking()
                .Include(b => b.User)
                .Include(b => b.Room)
                    .ThenInclude(r => r.Hotel)
                .Include(b => b.Room)
                    .ThenInclude(r => r.RoomType)
                .Include(b => b.Predictions)
                .OrderByDescending(b => b.CheckIn)
                .ToListAsync();
        }

        public async Task<bool> CancelByAdminAsync(int id)
        {
            Booking? booking = await _context.Bookings.FirstOrDefaultAsync(b => b.Id == id);
            return await CancelBookingAsync(booking);
        }

        // The same rule for guests and the admin
        private async Task<bool> CancelBookingAsync(Booking? booking)
        {
            if (booking == null || booking.CanBeCancelled(DateTime.Today) == false)
            {
                return false;
            }

            // Soft delete: the row stays for the history, only the status changes
            booking.Status = BookingStatus.Cancelled;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}