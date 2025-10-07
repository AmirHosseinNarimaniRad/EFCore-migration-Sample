using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace EFCoreMigrationOnMyDb
{
    public class AppDbContext : DbContext
    {
        public DbSet<ProjectManagementData> ProjectManagementData { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProjectManagementData>(entity =>
            {
                entity.ToTable("ProjectManagementData");

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.ProjectName).HasMaxLength(200);
                entity.Property(e => e.TaskName).HasMaxLength(200);
                entity.Property(e => e.AssignedTo).HasMaxLength(100);
                entity.Property(e => e.StartDate);
                entity.Property(e => e.DaysRequired);
                entity.Property(e => e.EndDate);
                entity.Property(e => e.CreatedAt).ValueGeneratedNever();
            });
        }
    }
}