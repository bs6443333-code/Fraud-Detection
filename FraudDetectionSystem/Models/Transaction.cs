// Models/Transaction.cs
// This class represents a single financial transaction stored in the database.
// Each property maps to a column in the "Transactions" SQL table.

namespace FraudDetectionSystem.Models
{
    public class Transaction
    {
        // Auto-incremented primary key in the database
        public int Id { get; set; }

        // Unique ID for each transaction (auto-generated GUID)
        public string TransactionId { get; set; } = Guid.NewGuid().ToString();

        // Who made the transaction
        public string UserId { get; set; } = string.Empty;

        // How much money was involved
        public decimal Amount { get; set; }

        // Where the purchase was made
        public string MerchantName { get; set; } = string.Empty;

        // Physical or IP location
        public string Location { get; set; } = string.Empty;

        // "Mobile", "Desktop", or "ATM"
        public string DeviceType { get; set; } = string.Empty;

        // "Online", "POS" (point of sale), or "ATM"
        public string TransactionType { get; set; } = string.Empty;

        // Exact date and time of the transaction
        public DateTime TransactionTime { get; set; } = DateTime.UtcNow;

        // ── ML Feature Inputs ──────────────────────────────────────────
        // How many transactions this user made in the last hour
        public float TransactionFrequency { get; set; }

        // How far (km) from the user's usual home/base location
        public float DistanceFromHome { get; set; }

        // ── ML Prediction Outputs ──────────────────────────────────────
        // True if the ML model classified this as fraud
        public bool IsFraudulent { get; set; } = false;

        // Confidence score from 0.0 (safe) to 1.0 (definitely fraud)
        public float FraudScore { get; set; } = 0f;

        // Human-readable result: "Safe", "Suspicious", or "Fraud"
        public string Status { get; set; } = "Pending";
    }
}
