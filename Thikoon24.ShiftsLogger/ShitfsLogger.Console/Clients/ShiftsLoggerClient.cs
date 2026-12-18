using ShiftsLogger.Models;
using System.Net.Http.Json;

namespace ShitfsLogger.Console.Clients;

internal class ShiftsLoggerClient(HttpClient client) : IShiftLoggerClient
{
    HttpClient _client = client;

    public async Task<Shift?> CreateShiftAsync(Shift shift)
    {
        var response = await _client.PostAsJsonAsync("shifts", shift);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<Shift>();
    }

    public async Task<Worker?> CreateWorkerAsync(Worker worker)
    {
        var response = await _client.PostAsJsonAsync("workers", worker);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<Worker>();
    }

    public async Task<bool> DeleteShiftAsync(int shiftId)
    {
        var response = await _client.DeleteAsync($"shifts/{shiftId}");

        if (!response.IsSuccessStatusCode)
        {
            return false;
        }

        return true;
    }

    public async Task<bool> DeleteWorkerAsync(int workerId)
    {
        var response = await _client.DeleteAsync($"workers/{workerId}");

        if (!response.IsSuccessStatusCode)
        {
            return false;
        }

        return true;
    }

    public async Task<Shift?> GetShiftByIdAsync(int shiftId)
    {
        var response = await _client.GetAsync($"shifts/{shiftId}");

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<Shift>();
    }

    public async Task<List<Shift>> GetShiftsAsync()
    {
        return await _client.GetFromJsonAsync<List<Shift>>("shifts") ?? new List<Shift>();
    }

    public async Task<Worker?> GetWorkerByIdAsync(int workerId)
    {
        var response = await _client.GetAsync($"workers/{workerId}");

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<Worker>();
    }

    public async Task<List<Worker>> GetWorkersAsync()
    {
        return await _client.GetFromJsonAsync<List<Worker>>("workers") ?? new List<Worker>();
    }

    public async Task<Shift?> UpdateShiftAsync(int shiftId, Shift shift)
    {
        var response = await _client.PutAsJsonAsync($"shifts/{shiftId}", shift);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<Shift>();
    }

    public async Task<Worker?> UpdateWorkerAsync(int workerId, Worker worker)
    {
        var response = await _client.PutAsJsonAsync($"workers/{workerId}", worker);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<Worker>();
    }

    public async Task<bool> WorkerNameAlreadyExistsAsync(string name, int? exceptWorkerId = null)
    {
        var workers = await GetWorkersAsync();

        return workers.Any(worker => worker.WorkerId != exceptWorkerId && string.Equals(worker.Name.Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}
