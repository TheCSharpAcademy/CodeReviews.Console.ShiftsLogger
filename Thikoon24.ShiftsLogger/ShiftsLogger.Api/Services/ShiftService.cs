using ShiftsLogger.Api.Data;

namespace ShiftsLogger.Api.Services;

public class ShiftService(ShiftsDbContext dbContext) : IShiftService
{
    private readonly ShiftsDbContext _dbContext = dbContext;
}
