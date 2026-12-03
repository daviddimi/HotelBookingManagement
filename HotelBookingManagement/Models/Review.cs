using System.ComponentModel.DataAnnotations;

namespace HotelBookingManagement.Models
{
    public class Review
    {
        public int Id { get; set; }
        [Range(1, 5)]
        public int Rating { get; set; }
        [Required, StringLength(1000, MinimumLength = 10)]
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public int HotelId { get; set; }
        public Hotel Hotel { get; set; } = null!;
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;
    }
}
