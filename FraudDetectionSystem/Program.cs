// Program.cs
// This is the application entry point — the first file that runs.
// It configures all services, middleware, and the HTTP request pipeline.

using Microsoft.EntityFrameworkCore;
using FraudDetectionSystem.Data;
using FraudDetectionSystem.Services;

var builder = WebApplication.CreateBuilder(args);

// ══════════════════════════════════════════════════════════════════════════
// REGISTER SERVICES (things the app needs to function)
// ══════════════════════════════════════════════════════════════════════════

// Adds support for API controllers (TransactionsController, etc.)
builder.Services.AddControllers();

// Adds Swagger — a browser UI to test your API endpoints
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() 
    { 
        Title   = "Fraud Detection API", 
        Version = "v1",
        Description = "ML-powered fraud detection for financial transactions"
    });
});

// Connect to SQL Server using the connection string in appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.CommandTimeout(60)  // 60 second query timeout
    ));

// Register FraudDetectionService as a Singleton.
// Singleton = only ONE instance is created for the whole application lifetime.
// This is important because the ML model is loaded once and reused for every request.
builder.Services.AddSingleton<FraudDetectionService>();

// Configure CORS (Cross-Origin Resource Sharing).
// This allows the HTML dashboard to call our API even if they are on different ports.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy
            .AllowAnyOrigin()   // Any domain can call the API
            .AllowAnyMethod()   // GET, POST, PUT, DELETE etc.
            .AllowAnyHeader()); // Any HTTP header
});

// ══════════════════════════════════════════════════════════════════════════
// BUILD THE APP AND CONFIGURE THE HTTP MIDDLEWARE PIPELINE
// ══════════════════════════════════════════════════════════════════════════

var app = builder.Build();

// Enable Swagger only in Development mode
// Visit https://localhost:5001/swagger to explore and test the API
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Fraud Detection API v1");
        c.DocumentTitle = "Fraud Detection API";
    });
}

// Serve index.html from the wwwroot folder when visiting https://localhost:5001
app.UseDefaultFiles();   // Looks for index.html automatically
app.UseStaticFiles();    // Serves files from wwwroot/

// Apply CORS policy before any request is handled
app.UseCors("AllowAll");

// Redirect HTTP to HTTPS for security
app.UseHttpsRedirection();

// Enable authorization middleware (required even if you don't have login yet)
app.UseAuthorization();

// Map all controller routes (e.g., GET /api/transactions)
app.MapControllers();

// ══════════════════════════════════════════════════════════════════════════
// DATABASE INITIALISATION
// Creates the database and tables automatically if they don't exist yet.
// You do NOT need to run any SQL scripts manually.
// ══════════════════════════════════════════════════════════════════════════
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    
    // EnsureCreated() creates the database schema based on your C# models.
    // This is fine for learning projects.
    // In production you would use Migrations instead.
    db.Database.EnsureCreated();
    Console.WriteLine(" Database initialised successfully.");
}

Console.WriteLine(" Fraud Detection System is running.");
Console.WriteLine(" Dashboard → https://localhost:5001");
Console.WriteLine(" API Docs  → https://localhost:5001/swagger");

app.Run();
