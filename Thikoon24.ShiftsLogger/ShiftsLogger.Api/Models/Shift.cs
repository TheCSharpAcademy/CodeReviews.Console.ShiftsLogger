namespace ShiftsLogger.Api.Models;

public class Shift
{
    public int ShiftId { get; set; }
    public int WorkerId { get; set; }
    public Worker? Worker { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public DateTime ShiftDate { get; set; }
}
