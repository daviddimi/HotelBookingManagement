using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
namespace HotelBookingManagement.Models
{
    public class PredictionHistory
    {
        public int Id { get; set; }
        [Required] public string HotelType { get; set; } = string.Empty;
        public int LeadTime { get; set; }
        public int StaysInWeekendNights { get; set; }
        public int StaysInWeekNights { get; set; }
        public int Adults { get; set; }
        public int Children { get; set; }
        [Required] public string DepositType { get; set; } = string.Empty;
        [Required] public string MarketSegment { get; set; } = string.Empty;
        public int PreviousCancellations { get; set; }
        public bool IsRepeatedGuest { get; set; }
        [Precision(18, 2)] public decimal Adr { get; set; }
        public int TotalOfSpecialRequests { get; set; }

        //Model output
        public bool PredictedCancel { get; set; }
        public float Probability { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;
        public int? BookingId { get; set; }
        public Booking? Booking { get; set; }
    }
}
