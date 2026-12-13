using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace HotelBookingManagement.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        [Range(1, 10)]
        public int Adults { get; set; }
        [Range(0, 10)]
        public int Children { get; set; }
        [Required, StringLength(30)]
        public string DepositType { get; set; } = "No Deposit";
        [Required, StringLength(30)]
        public string MarketSegment { get; set; } = "Online TA";
        [Range(0,5)]
        public int SpecialRequests { get; set; }
        [Precision(18,2)]
        public decimal TotalPrice { get; set; }

        // New bookings start as Confirmed; cancelling only changes the status, the row stays
        public BookingStatus Status { get; set; } = BookingStatus.Confirmed;
        public Payment? Payment { get; set; }

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;

        public int RoomId { get; set; }
        public Room Room { get; set; } = null!;
        public ICollection<PredictionHistory> Predictions { get; set; } = new List<PredictionHistory>();

        // A booking can be cancelled only while it is confirmed and before the check-in day
        public bool CanBeCancelled(DateTime today)
        {
            return Status == BookingStatus.Confirmed && CheckIn.Date > today.Date;
        }
    }
}
