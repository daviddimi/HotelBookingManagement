namespace HotelBookingManagement.ML
{
    // Results of testing the model. Saved to MLModels/metrics.json and shown in the Admin area.
    public class ModelMetrics
    {
        // Share of all test bookings the model got right (0..1)
        public double Accuracy { get; set; }

        // Balance between Precision and Recall (0..1)
        public double F1Score { get; set; }

        // How well the model separates cancelled from not cancelled (0.5 = guessing, 1 = perfect)
        public double Auc { get; set; }

        // Of the bookings predicted "cancelled", how many really were cancelled
        public double Precision { get; set; }

        // Of the bookings really cancelled, how many the model found
        public double Recall { get; set; }

        // How many rows were used to train and to test
        public int TrainRows { get; set; }
        public int TestRows { get; set; }

        // When the model was trained
        public DateTime TrainedOn { get; set; }
    }
}