namespace ShiftsLogger.Api.Data;

public class Shift
{
    public int ShiftId { get; set; }
    public int WorkerId { get; set; }
    public Worker Worker { get; set; } = null!;
    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
}
