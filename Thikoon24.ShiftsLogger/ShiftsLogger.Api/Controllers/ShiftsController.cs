using Microsoft.AspNetCore.Mvc;
using ShiftsLogger.Api.Models;
using ShiftsLogger.Api.Services;

namespace ShiftsLogger.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShiftsController(IShiftLoggerService shiftService) : ControllerBase
{
    private readonly IShiftLoggerService _shiftService = shiftService;

    [HttpGet]
    public async Task<ActionResult<List<Shift>>> GetShifts()
    {
        var shifts = await _shiftService.GetShiftsAsync();

        return Ok(shifts);
    }

    [HttpGet("{shiftId:int}")]
    public async Task<ActionResult<Shift>> GetShiftById(int shiftId)
    {
        var shift = await _shiftService.GetShiftByIdAsync(shiftId);
        if (shift == null)
        {
            return NotFound();
        }

        return Ok(shift);
    }

    [HttpPost]
    public async Task<ActionResult<Shift>> CreateShift(Shift shift)
    {
        var createdShift = await _shiftService.CreateShiftAsync(shift);

        if (createdShift.errorMessage != null)
        {
            return BadRequest(createdShift.errorMessage);
        }

        return CreatedAtAction(nameof(GetShiftById), new { shiftId = createdShift.shift.ShiftId }, createdShift.shift);
    }

    [HttpPut("{shiftId:int}")]
    public async Task<ActionResult<Shift>> UpdateShift(int shiftId, Shift shift)
    {
        if (shiftId != shift.ShiftId)
        {
            return BadRequest();
        }

        var result = await _shiftService.UpdateShiftAsync(shiftId, shift);

        if (result.errorMessage != null)
        {
            return BadRequest(result.errorMessage);
        }
        if (result.shift == null)
        {
            return NotFound();
        }

        return Ok(result.shift);
    }

    [HttpDelete("{shiftId:int}")]
    public async Task<ActionResult> DeleteShift(int shiftId)
    {
        var deletedShift = await _shiftService.DeleteShiftAsync(shiftId);
        if (deletedShift == null)
        {
            return NotFound();
        }

        return Ok(deletedShift);
    }
}
