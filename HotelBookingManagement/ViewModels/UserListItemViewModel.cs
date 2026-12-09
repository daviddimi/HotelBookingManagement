namespace HotelBookingManagement.ViewModels
{
    // One row of the admin users list
    public class UserListItemViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new List<string>();
        public int BookingsCount { get; set; }
        public int CancelledCount { get; set; }
        public int ReviewsCount { get; set; }
    }
}