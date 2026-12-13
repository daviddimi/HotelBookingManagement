using System.ComponentModel.DataAnnotations;

namespace HotelBookingManagement.ViewModels
{
    // The search bar: where, when and how many guests
    public class HotelSearchViewModel : IValidatableObject
    {
        [StringLength(80)]
        [Display(Name = "Destination")]
        public string? City { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Check-in")]
        public DateTime? CheckIn { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Check-out")]
        public DateTime? CheckOut { get; set; }

        [Range(1, 10)]
        public int Guests { get; set; } = 2;

        // Rules about the dates, they are checked only when the user gives dates
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (CheckIn == null && CheckOut == null)
            {
                yield break;
            }

            if (CheckIn == null || CheckOut == null)
            {
                yield return new ValidationResult("Choose both check-in and check-out dates.", new[] { nameof(CheckIn) });
                yield break;
            }

            if (CheckIn.Value.Date < DateTime.Today)
            {
                yield return new ValidationResult("Check-in cannot be in the past.", new[] { nameof(CheckIn) });
            }

            if (CheckOut.Value.Date <= CheckIn.Value.Date)
            {
                yield return new ValidationResult("Check-out must be after check-in.", new[] { nameof(CheckOut) });
            }
        }
    }
}