using Microsoft.ML.Data;

namespace HotelBookingManagement.ML
{
    // One booking, as the model sees it
    public class ModelInput
    {
        public string HotelType { get; set; } = string.Empty;
        public string DepositType { get; set; } = string.Empty;
        public string MarketSegment { get; set; } = string.Empty;

        public float LeadTime { get; set; }
        public float StaysInWeekendNights { get; set; }
        public float StaysInWeekNights { get; set; }
        public float Adults { get; set; }
        public float Children { get; set; }
        public float PreviousCancellations { get; set; }
        public float IsRepeatedGuest { get; set; }
        public float Adr { get; set; }
        public float TotalOfSpecialRequests { get; set; }

        // The answer we want the model to learn
        [ColumnName("Label")]
        public bool IsCanceled { get; set; }
    }
}