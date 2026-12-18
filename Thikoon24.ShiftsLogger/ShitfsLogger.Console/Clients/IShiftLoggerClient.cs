using ShiftsLogger.Models;

namespace ShitfsLogger.Console.Clients;

internal interface IShiftLoggerClient
{
    public Task<Shift?> CreateShiftAsync(Shift shift);
    public Task<List<Shift>> GetShiftsAsync();
    public Task<Shift?> GetShiftByIdAsync(int shiftId);
    public Task<Shift?> UpdateShiftAsync(int shiftId, Shift shift);
    public Task<bool> DeleteShiftAsync(int shiftId);
    public Task<Worker?> CreateWorkerAsync(Worker worker);
    public Task<List<Worker>> GetWorkersAsync();
    public Task<Worker?> GetWorkerByIdAsync(int workerId);
    public Task<Worker?> UpdateWorkerAsync(int workerId, Worker worker);
    public Task<bool> DeleteWorkerAsync(int workerId);
    public Task<bool> WorkerNameAlreadyExistsAsync(string name, int? exceptWorkerId = null);
}
