using HotelBookingManagement.Models;

namespace HotelBookingManagement.ViewModels
{
    // The hotel details page: the hotel, the chosen stay and the room types on offer
    public class HotelDetailsViewModel
    {
        public Hotel Hotel { get; set; } = null!;
        public HotelSearchViewModel Search { get; set; } = new HotelSearchViewModel();
        public List<RoomOfferViewModel> Offers { get; set; } = new List<RoomOfferViewModel>();

        // True when the logged-in user may write a review for this hotel
        public bool CanReview { get; set; }
        public ReviewCreateViewModel NewReview { get; set; } = new ReviewCreateViewModel();

        public bool HasDates
        {
            get { return Search.CheckIn != null && Search.CheckOut != null; }
        }

        // null when the hotel has no reviews yet
        public double? AverageRating
        {
            get
            {
                if (Hotel.Reviews.Count == 0)
                {
                    return null;
                }

                return Hotel.Reviews.Average(r => r.Rating);
            }
        }
    }
}