using System.ComponentModel;

namespace ShitfsLogger.Console.UI.Enums;

internal enum WorkerMenuOptions
{
    [Description("Create Worker")] CreateWorker,
    [Description("View Workers")] ViewWorkers,
    [Description("Update Worker")] UpdateWorker,
    [Description("Delete Worker")] DeleteWorker,
    [Description("Back")] Back
}
