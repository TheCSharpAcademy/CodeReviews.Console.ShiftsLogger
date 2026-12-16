using Microsoft.EntityFrameworkCore;
using ShiftsLogger.Api.Models;

namespace ShiftsLogger.Api.Data;

public class ShiftsDbContext(DbContextOptions<ShiftsDbContext> options) : DbContext(options)
{
    public DbSet<Shift> Shifts { get; set; } = null!;
    public DbSet<Worker> Workers { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Shift>()
            .HasOne(worker => worker.Worker)
            .WithMany(worker => worker.Shifts)
            .HasForeignKey(s => s.WorkerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
