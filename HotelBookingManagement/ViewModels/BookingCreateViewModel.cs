using System.ComponentModel.DataAnnotations;

namespace HotelBookingManagement.ViewModels
{
    // The booking form: which room type, when, who, and how to pay
    public class BookingCreateViewModel : IValidatableObject
    {
        // Payment is only simulated, we never ask for card numbers
        public static readonly string[] PaymentMethods = { "Card", "Cash at hotel" };

        // The longest stay we allow in one booking
        public const int MaxNights = 30;

        public int HotelId { get; set; }
        public int RoomTypeId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Check-in")]
        public DateTime? CheckIn { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Check-out")]
        public DateTime? CheckOut { get; set; }

        [Range(1, 10)]
        public int Adults { get; set; } = 1;

        [Range(0, 10)]
        public int Children { get; set; }

        [Range(0, 5)]
        [Display(Name = "Special requests (extra bed, late check-in...)")]
        public int SpecialRequests { get; set; }

        [Required]
        [Display(Name = "Payment method")]
        public string PaymentMethod { get; set; } = string.Empty;

        // Shown on the form only; the server always calculates them again
        public string HotelName { get; set; } = string.Empty;
        public string RoomTypeName { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public decimal PricePerNight { get; set; }
        public int Nights { get; set; }
        public decimal TotalPrice { get; set; }

        // Rules that need more than one field
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (CheckIn != null && CheckOut != null)
            {
                if (CheckIn.Value.Date < DateTime.Today)
                {
                    yield return new ValidationResult("Check-in cannot be in the past.", new[] { nameof(CheckIn) });
                }

                int nights = (CheckOut.Value.Date - CheckIn.Value.Date).Days;
                if (nights < 1)
                {
                    yield return new ValidationResult("Check-out must be after check-in.", new[] { nameof(CheckOut) });
                }
                else if (nights > MaxNights)
                {
                    yield return new ValidationResult("A booking can be at most " + MaxNights + " nights.", new[] { nameof(CheckOut) });
                }
            }

            if (PaymentMethods.Contains(PaymentMethod) == false)
            {
                yield return new ValidationResult("Choose a payment method from the list.", new[] { nameof(PaymentMethod) });
            }
        }
    }
}