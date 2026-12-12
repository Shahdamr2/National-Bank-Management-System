
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using NationalBank.Infrastructure.Data;

namespace NationalBank.Infrastructure
{
    public class NationalBankContextFactory
        : IDesignTimeDbContextFactory<NationalBankContext>
    {
        public NationalBankContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile(
                    "appsettings.json",
                    optional: false)
                .Build();

            var connectionString = configuration
                .GetConnectionString("DefaultConnection");

            var options = new DbContextOptionsBuilder<NationalBankContext>()
                .UseSqlServer(connectionString)
                .Options;

            return new NationalBankContext(options);
        }
    }
}
