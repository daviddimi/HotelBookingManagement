using Microsoft.EntityFrameworkCore;

namespace HotelBookingManagement.Models
{
    public class HistoricalBooking
    {
        public int Id { get; set; }
        public string HotelType { get; set; } = string.Empty;
        public int LeadTime { get; set; }
        public int StaysInWeekendNights { get; set; }
        public int StaysInWeekNights { get; set; }
        public int Adults { get; set; }
        public int Children { get; set; }
        public string DepositType { get; set; } = string.Empty;
        public string MarketSegment { get; set; } = string.Empty;
        public int PreviousCancellations { get; set; }
        public bool IsRepeatedGuest { get; set; }
        [Precision(18, 2)] public decimal Adr { get; set; }
        public int TotalOfSpecialRequests { get; set; }
        public bool IsCanceled { get; set; }
    }
}