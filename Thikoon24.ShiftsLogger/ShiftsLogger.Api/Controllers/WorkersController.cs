using Microsoft.AspNetCore.Mvc;
using ShiftsLogger.Api.Models;
using ShiftsLogger.Api.Services;

namespace ShiftsLogger.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkersController(IShiftLoggerService shiftService) : ControllerBase
{
    private readonly IShiftLoggerService _shiftService = shiftService;

    [HttpGet]
    public async Task<ActionResult<List<Worker>>> GetWorkers()
    {
        var workers = await _shiftService.GetWorkersAsync();

        return Ok(workers);
    }

    [HttpGet("{workerId:int}")]
    public async Task<ActionResult<Worker>> GetWorkerById(int workerId)
    {
        var worker = await _shiftService.GetWorkerByIdAsync(workerId);
        if (worker == null)
        {
            return NotFound();
        }

        return Ok(worker);
    }

    [HttpPost]
    public async Task<ActionResult<Worker>> CreateWorker(Worker worker)
    {
        var createdWorker = await _shiftService.CreateWorkerAsync(worker);

        return CreatedAtAction(nameof(GetWorkerById), new { workerId = createdWorker.WorkerId }, createdWorker);
    }

    [HttpPut("{workerId:int}")]
    public async Task<ActionResult<Worker>> UpdateWorker(int workerId, Worker worker)
    {
        if (workerId != worker.WorkerId)
        {
            return BadRequest();
        }

        var updatedWorker = await _shiftService.UpdateWorkerAsync(workerId, worker);
        if (updatedWorker == null)
        {
            return NotFound();
        }

        return Ok(updatedWorker);
    }

    [HttpDelete("{workerId:int}")]
    public async Task<ActionResult> DeleteWorker(int workerId)
    {
        var deletedWorker = await _shiftService.DeleteWorkerAsync(workerId);
        if (deletedWorker == null)
        {
            return NotFound();
        }

        return Ok(deletedWorker);
    }
}
