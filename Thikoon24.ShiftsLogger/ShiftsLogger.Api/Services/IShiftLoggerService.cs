using ShiftsLogger.Api.Models;

namespace ShiftsLogger.Api.Services;

public interface IShiftLoggerService
{
    public Task<List<Shift>> GetShiftsAsync();
    public Task<Shift?> GetShiftByIdAsync(int shiftId);
    public Task<(Shift shift, string? errorMessage)> CreateShiftAsync(Shift shift);
    public Task<(Shift? shift, string? errorMessage)> UpdateShiftAsync(int shiftId, Shift shift);
    public Task<string?> DeleteShiftAsync(int shiftId);
    public Task<List<Worker>> GetWorkersAsync();
    public Task<Worker?> GetWorkerByIdAsync(int workerId);
    public Task<Worker> CreateWorkerAsync(Worker worker);
    public Task<Worker?> UpdateWorkerAsync(int workerId, Worker worker);
    public Task<string?> DeleteWorkerAsync(int workerId);
}
