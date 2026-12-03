using Microsoft.ML.Data;

namespace HotelBookingManagement.ML
{
    // What the model returns
    public class ModelOutput
    {
        [ColumnName("PredictedLabel")]
        public bool PredictedCancel { get; set; }

        public float Probability { get; set; }
        public float Score { get; set; }
    }
}