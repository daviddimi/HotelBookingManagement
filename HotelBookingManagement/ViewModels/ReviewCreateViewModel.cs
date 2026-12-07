using System.ComponentModel.DataAnnotations;

namespace HotelBookingManagement.ViewModels
{
    // The review form on the hotel page
    public class ReviewCreateViewModel
    {
        public int HotelId { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; } = 5;

        [Required]
        [StringLength(1000, MinimumLength = 10)]
        [Display(Name = "Your review")]
        public string Comment { get; set; } = string.Empty;
    }
}