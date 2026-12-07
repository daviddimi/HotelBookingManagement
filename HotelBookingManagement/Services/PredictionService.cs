using HotelBookingManagement.Data;
using HotelBookingManagement.ML;
using HotelBookingManagement.Models;
using HotelBookingManagement.ViewModels;
using Microsoft.Extensions.ML;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingManagement.Services
{
    public class PredictionService : IPredictionService
    {
        // Must match the name in Program.cs (AddPredictionEnginePool)
        private const string ModelName = "CancelModel";

        // The model knows only "City Hotel" and "Resort Hotel"; hotels in these cities count as resorts
        private static readonly string[] ResortCities = { "Varna", "Burgas", "Bansko" };


        private readonly PredictionEnginePool<ModelInput, ModelOutput> _pool;
        private readonly ApplicationDbContext _context;
        private readonly IModelTrainerService _trainer;

        public PredictionService(PredictionEnginePool<ModelInput, ModelOutput> pool, ApplicationDbContext context, IModelTrainerService trainer)
        {
            _pool = pool;
            _context = context;
            _trainer = trainer;
        }

        public bool IsModelReady()
        {
            return _trainer.ModelExists();
        }


        public async Task<PredictionHistory?> GetByIdAsync(int id)
        {
            return await _context.PredictionHistories.FirstOrDefaultAsync(p => p.Id == id);
        }


        public async Task<List<PredictionHistory>> GetAllAsync()
        {
            return await _context.PredictionHistories
                .AsNoTracking()
                .Include(p => p.User)
                .OrderByDescending(p => p.CreatedOn)
                .ToListAsync();
        }

        public async Task<PredictionHistory> PredictAsync(PredictionInputViewModel input, string userId)
        {
            if (IsModelReady() == false)
            {
                throw new InvalidOperationException("The model is not trained yet.");
            }

            return await PredictAndSaveAsync(input, userId, null);
        }


        public async Task<PredictionHistory?> PredictForBookingAsync(int bookingId)
        {
            if (IsModelReady() == false)
            {
                return null;
            }

            Booking? booking = await _context.Bookings
                .AsNoTracking()
                .Include(b => b.Room)
                    .ThenInclude(r => r.Hotel)
                .FirstOrDefaultAsync(b => b.Id == bookingId);

            if (booking == null || booking.Room.Hotel == null)
            {
                return null;
            }

            PredictionInputViewModel input = await FromBookingAsync(booking, booking.Room.Hotel.City);
            return await PredictAndSaveAsync(input, booking.UserId, booking.Id);
        }

        // Runs the model and saves the result; bookingId is null for a manual prediction
        private async Task<PredictionHistory> PredictAndSaveAsync(PredictionInputViewModel input, string userId, int? bookingId)
        {
            ModelInput modelInput = ToModelInput(input);
            ModelOutput output = _pool.Predict(ModelName, modelInput);

            PredictionHistory history = ToHistory(input, userId);
            history.BookingId = bookingId;
            history.PredictedCancel = output.PredictedCancel;
            history.Probability = output.Probability;

            _context.PredictionHistories.Add(history);
            await _context.SaveChangesAsync();

            return history;
        }

        // Turns a real booking into the same fields the model was trained on
        private async Task<PredictionInputViewModel> FromBookingAsync(Booking booking, string city)
        {
            DateTime today = DateTime.Today;
            int nights = (booking.CheckOut - booking.CheckIn).Days;

            // In the dataset a weekend night is a Saturday or Sunday night
            int weekendNights = 0;
            for (DateTime night = booking.CheckIn; night < booking.CheckOut; night = night.AddDays(1))
            {
                if (night.DayOfWeek == DayOfWeek.Saturday || night.DayOfWeek == DayOfWeek.Sunday)
                {
                    weekendNights++;
                }
            }

            // The guest's other bookings tell us about their history with the hotel
            int previousCancellations = await _context.Bookings
                .CountAsync(b => b.UserId == booking.UserId && b.Id != booking.Id && b.Status == BookingStatus.Cancelled);
            bool isRepeatedGuest = await _context.Bookings
                .AnyAsync(b => b.UserId == booking.UserId && b.Id != booking.Id && b.Status != BookingStatus.Cancelled && b.CheckOut <= today);

            PredictionInputViewModel input = new PredictionInputViewModel();
            input.HotelType = ResortCities.Contains(city) ? "Resort Hotel" : "City Hotel";
            input.DepositType = booking.DepositType;
            input.MarketSegment = booking.MarketSegment;
            input.LeadTime = Math.Max((booking.CheckIn - today).Days, 0);
            input.StaysInWeekendNights = weekendNights;
            input.StaysInWeekNights = nights - weekendNights;
            input.Adults = booking.Adults;
            input.Children = booking.Children;
            input.PreviousCancellations = previousCancellations;
            input.IsRepeatedGuest = isRepeatedGuest;
            input.Adr = nights > 0 ? booking.TotalPrice / nights : 0;
            input.TotalOfSpecialRequests = booking.SpecialRequests;
            return input;
        }
        

        // Same conversion as in ModelTrainerService, so the model sees the same format
        private static ModelInput ToModelInput(PredictionInputViewModel input)
        {
            ModelInput modelInput = new ModelInput();
            modelInput.HotelType = input.HotelType;
            modelInput.DepositType = input.DepositType;
            modelInput.MarketSegment = input.MarketSegment;
            modelInput.LeadTime = input.LeadTime;
            modelInput.StaysInWeekendNights = input.StaysInWeekendNights;
            modelInput.StaysInWeekNights = input.StaysInWeekNights;
            modelInput.Adults = input.Adults;
            modelInput.Children = input.Children;
            modelInput.PreviousCancellations = input.PreviousCancellations;
            modelInput.IsRepeatedGuest = input.IsRepeatedGuest ? 1f : 0f;
            modelInput.Adr = (float)input.Adr;
            modelInput.TotalOfSpecialRequests = input.TotalOfSpecialRequests;
            return modelInput;
        }

        // Copies the form values into a history row
        private static PredictionHistory ToHistory(PredictionInputViewModel input, string userId)
        {
            PredictionHistory history = new PredictionHistory();
            history.HotelType = input.HotelType;
            history.DepositType = input.DepositType;
            history.MarketSegment = input.MarketSegment;
            history.LeadTime = input.LeadTime;
            history.StaysInWeekendNights = input.StaysInWeekendNights;
            history.StaysInWeekNights = input.StaysInWeekNights;
            history.Adults = input.Adults;
            history.Children = input.Children;
            history.PreviousCancellations = input.PreviousCancellations;
            history.IsRepeatedGuest = input.IsRepeatedGuest;
            history.Adr = input.Adr;
            history.TotalOfSpecialRequests = input.TotalOfSpecialRequests;
            history.UserId = userId;
            history.CreatedOn = DateTime.UtcNow;
            return history;
        }
    }
}