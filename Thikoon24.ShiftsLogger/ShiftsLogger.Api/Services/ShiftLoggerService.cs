using Microsoft.EntityFrameworkCore;
using ShiftsLogger.Api.Data;
using ShiftsLogger.Api.Models;

namespace ShiftsLogger.Api.Services;

public class ShiftLoggerService(ShiftsDbContext dbContext) : IShiftLoggerService
{
    private readonly ShiftsDbContext _dbContext = dbContext;

    public async Task<(Shift shift, string? errorMessage)> CreateShiftAsync(Shift shift)
    {
        if (shift.StartTime >= shift.EndTime)
        {
            return (shift, "Start time must be earlier than end time.");
        }

        if (!await WorkerExistsAsync(shift.WorkerId))
        {
            return (shift, $"Worker with id {shift.WorkerId} does not exist.");
        }

        shift.ShiftDate = shift.StartTime.Date;

        var duplicate = await _dbContext.Shifts.AnyAsync(existing => existing.WorkerId == shift.WorkerId && existing.ShiftDate == shift.ShiftDate);

        if (duplicate)
        {
            return (shift, "A shift for this worker already exists on this date.");
        }

        _dbContext.Shifts.Add(shift);
        await _dbContext.SaveChangesAsync();

        return (shift, null);
    }

    public async Task<Worker> CreateWorkerAsync(Worker worker)
    {
        _dbContext.Workers.Add(worker);
        await _dbContext.SaveChangesAsync();
        return worker;
    }

    public async Task<string?> DeleteShiftAsync(int shiftId)
    {
        var shift = await _dbContext.Shifts.FindAsync(shiftId);

        if (shift == null)
        {
            return null;
        }

        _dbContext.Shifts.Remove(shift);
        await _dbContext.SaveChangesAsync();

        return $"Successfully deleted shift with id {shiftId}";
    }

    public async Task<string?> DeleteWorkerAsync(int workerId)
    {
        var worker = await _dbContext.Workers.FindAsync(workerId);

        if (worker == null)
        {
            return null;
        }

        _dbContext.Workers.Remove(worker);
        await _dbContext.SaveChangesAsync();

        return $"Successfully deleted worker with id {workerId}";
    }

    public async Task<Shift?> GetShiftByIdAsync(int shiftId)
    {
        var shift = await _dbContext.Shifts.FindAsync(shiftId);
        return shift;
    }

    public async Task<List<Shift>> GetShiftsAsync()
    {
        return await _dbContext.Shifts.ToListAsync();
    }

    public async Task<Worker?> GetWorkerByIdAsync(int workerId)
    {
        var worker = await _dbContext.Workers.FindAsync(workerId);
        return worker;
    }

    public async Task<List<Worker>> GetWorkersAsync()
    {
        return await _dbContext.Workers.ToListAsync();
    }

    public async Task<(Shift? shift, string? errorMessage)> UpdateShiftAsync(int shiftId, Shift shift)
    {
        var savedShift = await _dbContext.Shifts.FindAsync(shiftId);
        if (savedShift == null)
        {
            return (null, null);
        }

        if (shift.StartTime >= shift.EndTime)
        {
            return (shift, "Start time must be earlier than end time.");
        }

        if (!await WorkerExistsAsync(shift.WorkerId))
        {
            return (shift, $"Worker with id {shift.WorkerId} does not exist.");
        }

        shift.ShiftDate = shift.StartTime.Date;

        var duplicate = await _dbContext.Shifts.AnyAsync(existing => existing.ShiftId != shiftId && existing.WorkerId == shift.WorkerId && existing.ShiftDate == shift.ShiftDate);

        if (duplicate)
        {
            return (shift, "A shift for this worker already exists on this date.");
        }

        _dbContext.Entry(savedShift).CurrentValues.SetValues(shift);
        await _dbContext.SaveChangesAsync();

        return (savedShift, null);
    }

    public async Task<Worker?> UpdateWorkerAsync(int workerId, Worker worker)
    {
        var savedWorker = await _dbContext.Workers.FindAsync(workerId);

        if (savedWorker == null)
        {
            return null;
        }

        _dbContext.Entry(savedWorker).CurrentValues.SetValues(worker);
        await _dbContext.SaveChangesAsync();

        return savedWorker;
    }

    private async Task<bool> WorkerExistsAsync(int workerId)
    {
        return await _dbContext.Workers.AnyAsync(w => w.WorkerId == workerId);
    }
}
