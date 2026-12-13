using HotelBookingManagement.Models;

namespace HotelBookingManagement.ViewModels
{
    // The hotels page: the search the user made and the hotels found
    public class HotelListViewModel
    {
        public HotelSearchViewModel Search { get; set; } = new HotelSearchViewModel();
        public List<Hotel> Hotels { get; set; } = new List<Hotel>();
    }
}