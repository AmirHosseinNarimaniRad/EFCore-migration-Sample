using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace EFCoreMigrationOnMyDb
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            // بارگذاری فایل appsettings.json و User Secrets
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .AddUserSecrets<Program>(optional: true)
                .Build();

            // خواندن Connection String
            var connectionString = configuration.GetConnectionString("SqlServer")
                                   ?? "Server=(localdb)\\MSSQLLocalDB;Database=MyDb;Trusted_Connection=True;TrustServerCertificate=True;"
;

            // ساخت DbContextOptions
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            // برگرداندن DbContext آماده
            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
