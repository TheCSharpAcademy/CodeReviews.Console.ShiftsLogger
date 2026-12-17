using System.ComponentModel;

namespace ShitfsLogger.Console.UI.Enums;

internal enum UpdateMenuOptions
{
    [Description("Change Worker Name")] ChangeWorkerName,
    [Description("Change Shift Time")] ChangeShiftTime,
    [Description("Confirm Changes")] Confirm,
    [Description("Cancel")] Cancel
}
