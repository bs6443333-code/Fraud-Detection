// Services/FraudDetectionService.cs
// This is the "brain" of the system.
// It handles three things:
//   1. Generating sample training data (used on first run)
//   2. Training the ML model using that data
//   3. Predicting whether a new transaction is fraudulent
//
// The trained model is saved to disk as "fraud_model.zip"
// so it does not need to re-train every time the app starts.

using Microsoft.ML;
using FraudDetectionSystem.MLModels;

namespace FraudDetectionSystem.Services
{
    public class FraudDetectionService
    {
        private readonly MLContext _mlContext;
        private ITransformer? _model;

        // Path where the trained model is saved on disk
        private readonly string _modelPath = "fraud_model.zip";

        public FraudDetectionService()
        {
            // MLContext is the starting point for all ML.NET operations.
            // seed: 42 makes results reproducible (same results every run).
            _mlContext = new MLContext(seed: 42);

            // On startup, either load the saved model or train a new one
            LoadOrTrainModel();
        }

		// ── 1. TRAIN THE MODEL ─────────────────────────────────────────────
		// Takes a list of historical transactions and teaches the model
		// to tell the difference between fraud and legitimate transactions.
		public void TrainModel(List<TransactionData> trainingData)
		{
			var dataView = _mlContext.Data.LoadFromEnumerable(trainingData);
			var split = _mlContext.Data.TrainTestSplit(dataView, testFraction: 0.2);

			// ── Step 1: Combine all features into one column ──
			var featurePipeline = _mlContext.Transforms.Concatenate("Features",
				nameof(TransactionData.Amount),
				nameof(TransactionData.HourOfDay),
				nameof(TransactionData.DayOfWeek),
				nameof(TransactionData.TransactionFrequency),
				nameof(TransactionData.DistanceFromHome));

			// ── Step 2: Define the trainer separately ────────
			var trainer = _mlContext.BinaryClassification.Trainers.FastForest(
				labelColumnName: "Label",
				featureColumnName: "Features");

			// ── Step 3: Chain them together ──────────────────
			var pipeline = featurePipeline.Append(trainer);

			Console.WriteLine("Training ML model, please wait...");
			_model = pipeline.Fit(split.TrainSet);

			var predictions = _model.Transform(split.TestSet);
			var metrics = _mlContext.BinaryClassification
				.Evaluate(predictions, labelColumnName: "Label");

			Console.WriteLine($"Model Accuracy : {metrics.Accuracy:P2}");
			Console.WriteLine($"AUC Score      : {metrics.AreaUnderRocCurve:P2}");

			_mlContext.Model.Save(_model, dataView.Schema, _modelPath);
			Console.WriteLine("Model saved successfully.");
		}

		// ── 2. PREDICT A SINGLE TRANSACTION ───────────────────────────────
		// Takes one transaction's features and returns a fraud prediction.
		public FraudPredictionResult Predict(TransactionData input)
        {
            if (_model == null)
                throw new InvalidOperationException("Model has not been trained or loaded.");

            // PredictionEngine is optimised for single, real-time predictions
            var engine = _mlContext.Model
                .CreatePredictionEngine<TransactionData, FraudPredictionResult>(_model);

            return engine.Predict(input);
        }

        // ── 3. LOAD SAVED MODEL OR TRAIN FRESH ────────────────────────────
        private void LoadOrTrainModel()
        {
            if (File.Exists(_modelPath))
            {
                Console.WriteLine(" Loading saved ML model from disk...");
                using var stream = File.OpenRead(_modelPath);
                _model = _mlContext.Model.Load(stream, out _);
                Console.WriteLine(" Model loaded successfully.");
            }
            else
            {
                // First time running — no saved model exists yet
                Console.WriteLine(" No saved model found. Training with sample data...");
                var sampleData = GenerateSampleTrainingData();
                TrainModel(sampleData);
            }
        }

        // ── 4. GENERATE SAMPLE TRAINING DATA ──────────────────────────────
        // Creates 1000 fake transactions (800 legitimate + 200 fraudulent).
        // Used only on first run. Replace with real data for production.
        //
        // Pattern differences between legitimate and fraudulent:
        //   Legitimate → small amount, daytime, low frequency, near home
        //   Fraudulent → large amount, late night, many rapid txns, far from home
        public List<TransactionData> GenerateSampleTrainingData()
        {
            var rng  = new Random(42);
            var data = new List<TransactionData>();

            // ── 800 legitimate transactions ───────────────────────────
            for (int i = 0; i < 800; i++)
            {
                data.Add(new TransactionData
                {
                    Amount               = (float)(rng.NextDouble() * 500 + 5),   // $5–$505
                    HourOfDay            = (float)rng.Next(7, 22),                // 7 AM–10 PM
                    DayOfWeek            = (float)rng.Next(0, 7),
                    TransactionFrequency = (float)rng.Next(1, 5),                 // 1–4 per hour
                    DistanceFromHome     = (float)(rng.NextDouble() * 20),        // 0–20 km
                    Label                = false                                   // NOT fraud
                });
            }

            // ── 200 fraudulent transactions ───────────────────────────
            for (int i = 0; i < 200; i++)
            {
                data.Add(new TransactionData
                {
                    Amount               = (float)(rng.NextDouble() * 6000 + 1000), // $1000–$7000
                    HourOfDay            = (float)rng.Next(0, 5),                   // Midnight–5 AM
                    DayOfWeek            = (float)rng.Next(0, 7),
                    TransactionFrequency = (float)rng.Next(10, 30),                  // 10–30 per hour
                    DistanceFromHome     = (float)(rng.NextDouble() * 900 + 200),    // 200–1100 km
                    Label                = true                                       // FRAUD
                });
            }

            Console.WriteLine($" Generated {data.Count} training samples (800 safe + 200 fraud).");
            return data;
        }
    }
}
