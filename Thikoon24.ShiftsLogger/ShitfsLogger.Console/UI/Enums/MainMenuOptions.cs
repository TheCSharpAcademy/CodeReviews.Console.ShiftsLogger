using System.ComponentModel;

namespace ShitfsLogger.Console.UI.Enums;

internal enum MainMenuOptions
{
    [Description("Manage Shifts")] ManageShifts,
    [Description("Manage Workers")] ManageWorkers,
    [Description("Exit")] Exit
}
