using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace CosplayRentalWeb.Data
{
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

            // Đọc chuỗi kết nối từ appsettings.json hoặc environment variable
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .AddEnvironmentVariables()
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? Environment.GetEnvironmentVariable("DATABASE_URL");

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string not found.");
            }

            // Check if using PostgreSQL or SQL Server
            if (connectionString.Contains("Host=") || connectionString.Contains("postgres://"))
            {
                // PostgreSQL connection string
                if (connectionString.StartsWith("postgres://"))
                {
                    // Convert postgres:// URL to Npgsql format
                    var uri = new Uri(connectionString);
                    var dbName = uri.AbsolutePath.TrimStart('/');
                    var userId = uri.UserInfo.Split(':')[0];
                    var password = uri.UserInfo.Split(':')[1];
                    connectionString = $"Host={uri.Host};Port={uri.Port};Database={dbName};Username={userId};Password={password};SSL Mode=Require;Trust Server Certificate=true";
                }
                
                optionsBuilder.UseNpgsql(connectionString);
            }
            else
            {
                // SQL Server connection string
                optionsBuilder.UseSqlServer(connectionString);
            }

            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}
