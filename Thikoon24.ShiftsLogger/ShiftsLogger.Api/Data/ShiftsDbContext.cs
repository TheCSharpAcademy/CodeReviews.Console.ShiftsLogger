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
            .HasOne(shift => shift.Worker)
            .WithMany(worker => worker.Shifts)
            .HasForeignKey(shift => shift.WorkerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Shift>()
            .HasIndex(shift => new { shift.WorkerId, shift.ShiftDate })
            .IsUnique();

        modelBuilder.Entity<Worker>()
            .HasIndex(worker => worker.Name)
            .IsUnique();

        modelBuilder.Entity<Worker>().HasData(
            new Worker { WorkerId = 1, Name = "Alex Morgan" },
            new Worker { WorkerId = 2, Name = "Sam Taylor" }
        );

        modelBuilder.Entity<Shift>().HasData(
            new Shift
            {
                ShiftId = 1,
                WorkerId = 1,
                ShiftDate = new DateTime(2026, 12, 1),
                StartTime = new DateTime(2026, 12, 1, 8, 0, 0),
                EndTime = new DateTime(2026, 12, 1, 16, 0, 0)
            },
            new Shift
            {
                ShiftId = 2,
                WorkerId = 2,
                ShiftDate = new DateTime(2026, 12, 1),
                StartTime = new DateTime(2026, 12, 1, 9, 0, 0),
                EndTime = new DateTime(2026, 12, 1, 17, 0, 0)
            }
        );
    }
}
