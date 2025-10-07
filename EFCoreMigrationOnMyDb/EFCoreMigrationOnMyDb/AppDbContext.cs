using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace EFCoreMigrationOnMyDb
{
    public class AppDbContext : DbContext
    {
        public DbSet<ProjectManagementData> ProjectManagementDatas { get; set; }

        // ctor برای اجرای معمول
        public AppDbContext() : base(GetOptionsFromConfig()) { }

        // ctor برای EF Core tools / DI
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        private static DbContextOptions<AppDbContext> GetOptionsFromConfig()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .AddUserSecrets<Program>(optional: true)
                .Build();

            var conn = configuration.GetConnectionString("SqlServer")
                       ?? "Server=(localdb)\\MSSQLLocalDB;Database=[My Db];Trusted_Connection=True;TrustServerCertificate=True;";

            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlServer(conn);
            return optionsBuilder.Options;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProjectManagementData>(b =>
            {
                b.ToTable("ProjectManagementData");
                
                // کلید اصلی — چون میخوای پارامتری باشه:
                b.HasKey(x => x.Id);
                b.Property(x => x.Id).ValueGeneratedNever();

                b.Property(x => x.ProjectName).HasMaxLength(200);
                b.Property(x => x.TaskName).HasMaxLength(200);
                b.Property(x => x.AssignedTo).HasMaxLength(100);

                // CreatedAt را دیتابیس هنگام INSERT مقداردهی کند
                b.Property(x => x.CreatedAt).HasColumnType("datetime2(4)").HasDefaultValueSql("GETDATE()");
                   
                b.Property(x=> x.StartDate).HasColumnType("date");



                // (اختیاری) اگر می‌خواهی EndDate بصورت computed در SQL باشد:
                // b.Property(x => x.EndDate).HasComputedColumnSql("DATEADD(day, DaysRequired, StartDate)");
            });
        }
    }
}
