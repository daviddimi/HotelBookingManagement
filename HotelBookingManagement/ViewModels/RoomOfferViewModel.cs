namespace HotelBookingManagement.ViewModels
{
    // One room type a hotel can offer for the chosen stay
    public class RoomOfferViewModel
    {
        public int RoomTypeId { get; set; }
        public string RoomTypeName { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public decimal PricePerNight { get; set; }
        public int FreeRooms { get; set; }

        // 0 when the user has not chosen dates yet
        public int Nights { get; set; }
        public decimal TotalPrice { get; set; }
    }
}