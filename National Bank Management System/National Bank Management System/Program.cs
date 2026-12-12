
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NationalBank.Infrastructure.Data;

// Load configuration from appsettings.json
var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

// Get connection string
var connectionString = configuration
    .GetConnectionString("DefaultConnection");

// Configure DbContext
var options = new DbContextOptionsBuilder<NationalBankContext>()
    .UseSqlServer(connectionString)
    .Options;

// Create DbContext
using var context = new NationalBankContext(options);

Console.WriteLine("National Bank Database Configuration Completed!");
