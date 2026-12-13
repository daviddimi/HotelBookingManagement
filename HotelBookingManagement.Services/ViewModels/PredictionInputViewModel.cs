using System.ComponentModel.DataAnnotations;

namespace HotelBookingManagement.ViewModels
{
    // What the user fills in on the prediction form
    public class PredictionInputViewModel : IValidatableObject
    {
        // Allowed values for the dropdowns (taken from the dataset)
        public static readonly string[] HotelTypes = { "City Hotel", "Resort Hotel" };
        public static readonly string[] DepositTypes = { "No Deposit", "Non Refund", "Refundable" };
        public static readonly string[] MarketSegments = { "Online TA", "Offline TA/TO", "Groups", "Direct", "Corporate", "Complementary", "Aviation" };

        [Required]
        [Display(Name = "Hotel type")]
        public string HotelType { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Deposit type")]
        public string DepositType { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Market segment")]
        public string MarketSegment { get; set; } = string.Empty;

        [Range(0, 750)]
        [Display(Name = "Lead time (days)")]
        public int LeadTime { get; set; }

        [Range(0, 20)]
        [Display(Name = "Weekend nights")]
        public int StaysInWeekendNights { get; set; }

        [Range(0, 50)]
        [Display(Name = "Week nights")]
        public int StaysInWeekNights { get; set; }

        [Range(1, 10)]
        public int Adults { get; set; } = 2;

        [Range(0, 10)]
        public int Children { get; set; }

        [Range(0, 30)]
        [Display(Name = "Previous cancellations")]
        public int PreviousCancellations { get; set; }

        [Display(Name = "Repeated guest")]
        public bool IsRepeatedGuest { get; set; }

        [Range(0.0, 1000.0)]
        [Display(Name = "Average daily rate")]
        public decimal Adr { get; set; }

        [Range(0, 5)]
        [Display(Name = "Special requests")]
        public int TotalOfSpecialRequests { get; set; }

        // Rules that need more than one field, or a check against the lists above
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (StaysInWeekendNights + StaysInWeekNights == 0)
            {
                yield return new ValidationResult("The stay must be at least 1 night.", new[] { nameof(StaysInWeekNights) });
            }

            if (HotelTypes.Contains(HotelType) == false)
            {
                yield return new ValidationResult("Choose a hotel type from the list.", new[] { nameof(HotelType) });
            }

            if (DepositTypes.Contains(DepositType) == false)
            {
                yield return new ValidationResult("Choose a deposit type from the list.", new[] { nameof(DepositType) });
            }

            if (MarketSegments.Contains(MarketSegment) == false)
            {
                yield return new ValidationResult("Choose a market segment from the list.", new[] { nameof(MarketSegment) });
            }
        }
    }
}