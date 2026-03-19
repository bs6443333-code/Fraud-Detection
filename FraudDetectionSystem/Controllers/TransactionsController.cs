// Controllers/TransactionsController.cs
// This controller handles all HTTP requests from the frontend dashboard.
//
// Available endpoints:
//   GET  /api/transactions           → returns last 100 transactions
//   GET  /api/transactions/stats     → returns summary numbers for dashboard cards
//   POST /api/transactions/analyze   → analyzes a new transaction with the ML model
//   GET  /api/transactions/{id}      → returns one transaction by its ID

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FraudDetectionSystem.Data;
using FraudDetectionSystem.Models;
using FraudDetectionSystem.Services;
using FraudDetectionSystem.MLModels;

namespace FraudDetectionSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]  // → api/transactions
    public class TransactionsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly FraudDetectionService _fraud;

        // ASP.NET Core automatically injects these via Dependency Injection
        public TransactionsController(AppDbContext db, FraudDetectionService fraud)
        {
            _db    = db;
            _fraud = fraud;
        }

        // ── GET /api/transactions ──────────────────────────────────────────
        // Returns the most recent 100 transactions from the database.
        // The dashboard table calls this every 15 seconds to stay up to date.
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var transactions = await _db.Transactions
                .OrderByDescending(t => t.TransactionTime)   // newest first
                .Take(100)
                .ToListAsync();

            return Ok(transactions);
        }

        // ── GET /api/transactions/stats ────────────────────────────────────
        // Returns aggregate statistics for the four dashboard summary cards.
        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var total    = await _db.Transactions.CountAsync();
            var fraud    = await _db.Transactions.CountAsync(t => t.IsFraudulent);
            var totalAmt = await _db.Transactions.SumAsync(t => (decimal?)t.Amount) ?? 0;
            var fraudAmt = await _db.Transactions
                               .Where(t => t.IsFraudulent)
                               .SumAsync(t => (decimal?)t.Amount) ?? 0;

            return Ok(new
            {
                TotalTransactions = total,
                FraudulentCount   = fraud,
                SafeCount         = total - fraud,
                FraudRate         = total > 0 ? Math.Round((double)fraud / total * 100, 1) : 0,
                TotalAmount       = totalAmt,
                FraudAmount       = fraudAmt
            });
        }

        // ── POST /api/transactions/analyze ────────────────────────────────
        // Main endpoint. Receives a transaction from the dashboard form,
        // runs the ML model on it, saves the result, and returns the verdict.
        [HttpPost("analyze")]
        public async Task<IActionResult> Analyze([FromBody] Transaction transaction)
        {
            // Validate that required fields are present
            if (transaction == null)
                return BadRequest("Transaction data is required.");

            if (transaction.Amount <= 0)
                return BadRequest("Amount must be greater than zero.");

            // ── Step 1: Build ML input from the transaction fields ─────
            var mlInput = new TransactionData
            {
                Amount               = (float)transaction.Amount,
                HourOfDay            = (float)transaction.TransactionTime.Hour,
                DayOfWeek            = (float)transaction.TransactionTime.DayOfWeek,
                TransactionFrequency = transaction.TransactionFrequency,
                DistanceFromHome     = transaction.DistanceFromHome
            };

            // ── Step 2: Run the ML model ──────────────────────────────
            FraudPredictionResult result;
            try
            {
                result = _fraud.Predict(mlInput);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"ML prediction failed: {ex.Message}");
            }

            // ── Step 3: Write results back to the transaction ─────────
            transaction.IsFraudulent = result.IsFraud;
            transaction.FraudScore   = result.Probability;

            // Classify into 3 risk levels based on the probability score
            transaction.Status = result.Probability switch
            {
                > 0.75f => "Fraud",       // 75%+ confidence → Fraud
                > 0.45f => "Suspicious",  // 45–75%          → Suspicious
                _       => "Safe"         // Under 45%       → Safe
            };

            // ── Step 4: Save to the database ──────────────────────────
            _db.Transactions.Add(transaction);
            await _db.SaveChangesAsync();

            // ── Step 5: Build a friendly message for the dashboard ────
            string message = transaction.Status switch
            {
                "Fraud"      => "ALERT: This transaction has been flagged as FRAUDULENT and blocked.",
                "Suspicious" => "WARNING: This transaction looks suspicious and has been queued for review.",
                _            => "This transaction appears safe and has been approved."
            };

            // Return the result to the frontend
            return Ok(new
            {
                transaction.Id,
                transaction.TransactionId,
                transaction.Status,
                FraudScorePercent = Math.Round(result.Probability * 100, 1),
                transaction.IsFraudulent,
                Message = message
            });
        }

        // ── GET /api/transactions/{id} ─────────────────────────────────────
        // Returns a single transaction by its database ID.
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var transaction = await _db.Transactions.FindAsync(id);

            if (transaction == null)
                return NotFound($"Transaction with ID {id} was not found.");

            return Ok(transaction);
        }
    }
}
