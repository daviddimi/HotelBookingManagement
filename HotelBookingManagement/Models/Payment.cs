using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System.ComponentModel.DataAnnotations;

namespace HotelBookingManagement.Models
{
    public class Payment
    {
         public int Id { get; set; }
        [Precision(18, 2)]
        public decimal Amount { get; set; }
        [Required, StringLength(30)]
        public string Method { get; set; } = string.Empty;
        public DateTime PaidOn { get; set; } = DateTime.UtcNow;

        public int BookingId { get; set; }
        public Booking Booking { get; set; } = null!;
    }
}
