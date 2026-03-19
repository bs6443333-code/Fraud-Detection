// MLModels/FraudPrediction.cs
// These two classes define what goes INTO the ML model and what comes OUT.
//
// TransactionData  → INPUT  (features the model analyses)
// FraudPredictionResult → OUTPUT (what the model predicts)

using Microsoft.ML.Data;

namespace FraudDetectionSystem.MLModels
{
    /// <summary>
    /// INPUT class — the numbers we feed into the ML model for each transaction.
    /// ML.NET reads these properties as "features" to base its decision on.
    /// </summary>
    public class TransactionData
    {
        // Transaction amount in dollars (e.g., 250.00)
        [LoadColumn(0)]
        public float Amount { get; set; }

        // Hour of day the transaction happened (0 = midnight, 23 = 11 PM)
        [LoadColumn(1)]
        public float HourOfDay { get; set; }

        // Day of week (0 = Sunday, 6 = Saturday)
        [LoadColumn(2)]
        public float DayOfWeek { get; set; }

        // How many transactions the same user made in the last hour
        [LoadColumn(3)]
        public float TransactionFrequency { get; set; }

        // Distance in km from the user's usual home/base location
        [LoadColumn(4)]
        public float DistanceFromHome { get; set; }

        // Training label: true = this was a real fraud case, false = legitimate
        // Only used during training, not during prediction
        [LoadColumn(5)]
        public bool Label { get; set; }
    }

    /// <summary>
    /// OUTPUT class — what the ML model returns after analysing a transaction.
    /// </summary>
    public class FraudPredictionResult
    {
        // The model's yes/no decision: true = fraud detected
        [ColumnName("PredictedLabel")]
        public bool IsFraud { get; set; }

        // Confidence score between 0.0 and 1.0
        // e.g. 0.92 means the model is 92% confident this is fraud
        [ColumnName("Probability")]
        public float Probability { get; set; }

        // Raw numeric score before it was converted to a probability
        [ColumnName("Score")]
        public float Score { get; set; }
    }
}
