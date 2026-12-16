using Microsoft.EntityFrameworkCore;

namespace ShiftsLogger.Api.Data;

public class ShiftsDbContext(DbContextOptions<ShiftsDbContext> options) : DbContext(options)
{
    DbSet<Shift> Shifts { get; set; } = null!;
    DbSet<Worker> Workers { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Shift>()
            .HasOne(worker => worker.Worker)
            .WithMany(worker => worker.Shifts)
            .HasForeignKey(s => s.WorkerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
