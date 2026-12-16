using Microsoft.AspNetCore.Mvc;
using ShiftsLogger.Api.Services;

namespace ShiftsLogger.Api.Controllers;

public class ShiftsController(IShiftService shiftService) : ControllerBase
{
    private readonly IShiftService _shiftService = shiftService;
}
