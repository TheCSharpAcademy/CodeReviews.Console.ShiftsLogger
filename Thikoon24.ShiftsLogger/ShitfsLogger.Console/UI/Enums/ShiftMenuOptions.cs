using System.ComponentModel;

namespace ShitfsLogger.Console.UI.Enums;

internal enum ShiftMenuOptions
{
    [Description("Create Shift")] CreateShift,
    [Description("View Shifts")] ViewShifts,
    [Description("Update Shift")] UpdateShift,
    [Description("Delete Shift")] DeleteShift,
    [Description("Back")] Back
}
