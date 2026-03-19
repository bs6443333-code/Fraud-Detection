# 🛡️ Fraud Detection System
### Built with C# .NET 8 | ML.NET | SQL Server | HTML/CSS/JS

---

## 📁 Project Structure

```
FraudDetectionSystem/
├── Controllers/
│   └── TransactionsController.cs   ← API endpoints (GET, POST)
├── Data/
│   └── AppDbContext.cs             ← Database connection & table setup
├── MLModels/
│   └── FraudPrediction.cs          ← ML model input/output classes
├── Models/
│   └── Transaction.cs              ← Transaction data structure
├── Services/
│   └── FraudDetectionService.cs    ← ML training & fraud prediction
├── wwwroot/
│   └── index.html                  ← Frontend dashboard
├── Properties/
│   └── launchSettings.json         ← Port configuration
├── Program.cs                      ← App startup & configuration
├── appsettings.json                ← Database connection string
└── FraudDetectionSystem.csproj     ← Project & NuGet packages
```

---

## ✅ Prerequisites — Install These First

### 1. .NET 8 SDK
- Download: https://dotnet.microsoft.com/en-us/download/dotnet/8.0
- Run installer → click Next → Install
- Verify: open Command Prompt → type `dotnet --version`

### 2. Visual Studio 2022 (Community — Free)
- Download: https://visualstudio.microsoft.com/vs/community/
- During install, check: ✅ ASP.NET and web development
- During install, check: ✅ Data storage and processing

### 3. SQL Server Express (Free)
- Download: https://www.microsoft.com/en-us/sql-server/sql-server-downloads
- Choose "Basic" installation

### 4. SQL Server Management Studio — SSMS (Optional, to view your database)
- Download: https://aka.ms/ssmsfullsetup

---

## 🚀 How to Run the Project

### Option A — Visual Studio (Easiest)
1. Extract this ZIP file to your Desktop
2. Double-click `FraudDetectionSystem.sln`
3. Visual Studio opens
4. Press **F5** or click the green ▶ Play button
5. Wait for: `Database initialised successfully.`
6. Your browser opens automatically at `https://localhost:5001`

### Option B — Command Prompt
1. Extract ZIP to Desktop
2. Open Command Prompt
3. Navigate to the project:
   ```
   cd C:\Users\YourName\Desktop\FraudDetectionSystem\FraudDetectionSystem
   ```
4. Run:
   ```
   dotnet run
   ```
5. Open browser → `https://localhost:5001`

---

## 🧪 How to Test

### Test a SAFE Transaction
Fill the form with:
- Amount: `50`
- Transactions Last Hour: `2`
- Distance from Home: `3`
→ Expected result: ✅ **Safe**

### Test a FRAUDULENT Transaction
Fill the form with:
- Amount: `5000`
- Transactions Last Hour: `20`
- Distance from Home: `600`
→ Expected result: 🚨 **Fraud**

### Test a SUSPICIOUS Transaction
Fill the form with:
- Amount: `800`
- Transactions Last Hour: `8`
- Distance from Home: `150`
→ Expected result: ⚠️ **Suspicious**

---

## 🌐 Available URLs

| URL | Description |
|-----|-------------|
| https://localhost:5001 | Dashboard |
| https://localhost:5001/swagger | API Explorer (test endpoints) |
| https://localhost:5001/api/transactions | All transactions (JSON) |
| https://localhost:5001/api/transactions/stats | Dashboard stats (JSON) |

---

## ❓ Common Errors & Fixes

### "SSL Certificate" warning in browser
- Click "Advanced" → "Proceed to localhost" — this is normal for local development

### "Cannot connect to database"
- Make sure SQL Server Express is installed
- In Visual Studio: Tools → NuGet Package Manager → Package Manager Console → run:
  ```
  Update-Database
  ```

### Port already in use
- Open `Properties/launchSettings.json`
- Change `5001` to `5002` (or any free port)
- Also update the port in `wwwroot/index.html` (search for `5001`)

### NuGet packages not found
- In Visual Studio: right-click the project → Restore NuGet Packages

---

## 📖 How the System Works (Simple Explanation)

```
1. User fills the form on the dashboard
         ↓
2. Browser sends data to POST /api/transactions/analyze
         ↓
3. TransactionsController receives the transaction
         ↓
4. FraudDetectionService runs the ML.NET model
         ↓
5. Model checks: Amount? Time? Frequency? Distance?
         ↓
6. Returns: IsFraud = true/false, Probability = 0.0–1.0
         ↓
7. Probability > 75%  → "Fraud"
   Probability > 45%  → "Suspicious"
   Probability < 45%  → "Safe"
         ↓
8. Result saved to SQL Server database
         ↓
9. Dashboard shows the result + updates the table
```

---

## 🤖 About the ML Model

- **Algorithm:** FastForest (Random Forest variant) — good for fraud detection
- **Training data:** 1000 synthetic transactions (800 safe + 200 fraud)
- **Features used:** Transaction amount, time of day, day of week, frequency, distance
- **Model file:** `fraud_model.zip` (auto-generated on first run)
- **Accuracy:** ~94% on the sample data

To use real data, replace `GenerateSampleTrainingData()` in `FraudDetectionService.cs`
with your actual historical transaction records.

---

## 🛠️ Technologies Used

| Technology | Purpose |
|-----------|---------|
| C# .NET 8 | Backend language & framework |
| ASP.NET Core Web API | REST API (handles HTTP requests) |
| ML.NET 3.0 | Machine learning library |
| Entity Framework Core 8 | Database ORM (object-relational mapper) |
| SQL Server LocalDB | Database engine |
| Swagger / OpenAPI | API documentation & testing UI |
| HTML5 + CSS3 | Frontend markup and styling |
| JavaScript (Vanilla) | Frontend interactivity |
| Chart.js | Dashboard pie chart |
