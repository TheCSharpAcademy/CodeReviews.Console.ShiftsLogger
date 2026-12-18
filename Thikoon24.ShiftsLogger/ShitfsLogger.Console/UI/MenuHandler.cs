using ShiftsLogger.Models;
using ShitfsLogger.Console.Clients;
using ShitfsLogger.Console.Helpers;
using ShitfsLogger.Console.UI.Enums;
using Spectre.Console;

namespace ShitfsLogger.Console.UI;

internal class MenuHandler(IShiftLoggerClient client)
{
    private readonly IShiftLoggerClient _client = client;

    public async Task RunAsync()
    {
        while (true)
        {
            try
            {
                var mainMenuOption = UserInput.GetMenuOption<MainMenuOptions>("Select an option:");
                AnsiConsole.Clear();
                switch (mainMenuOption)
                {
                    case MainMenuOptions.ManageShifts:
                        await HandleShiftsMenuAsync();
                        break;
                    case MainMenuOptions.ManageWorkers:
                        await HandleWorkersMenuAsync();
                        break;
                    case MainMenuOptions.Exit:
                        AnsiConsole.WriteLine("Exiting the application. Goodbye!");
                        return;
                }
            }
            catch (HttpRequestException)
            {
                UserInput.ShowError("Could not reach the API. Check that it is running.");
            }
            catch (TaskCanceledException)
            {
                UserInput.ShowError("The API request timed out.");
            }
        }
    }

    private async Task HandleShiftsMenuAsync()
    {
        while (true)
        {
            var shiftMenuOption = UserInput.GetMenuOption<ShiftMenuOptions>("Select an option:");
            AnsiConsole.Clear();
            switch (shiftMenuOption)
            {
                case ShiftMenuOptions.CreateShift:
                    await CreateShiftMenuAsync();
                    break;
                case ShiftMenuOptions.ViewShifts:
                    await ViewShiftsAsync();
                    break;
                case ShiftMenuOptions.UpdateShift:
                    await UpdateShiftMenuAsync();
                    break;
                case ShiftMenuOptions.DeleteShift:
                    await DeleteShiftMenuAsync();
                    break;
                case ShiftMenuOptions.Back:
                    AnsiConsole.Clear();
                    return;
            }
        }
    }

    private async Task CreateShiftMenuAsync()
    {
        var workers = await _client.GetWorkersAsync();

        if (!workers.Any())
        {
            UserInput.ShowWarning("No workers available. Please create a worker first.");
            return;
        }

        var worker = UserInput.GetOptionFromList("Select a worker for the shift:", workers, worker => worker.Name);
        AnsiConsole.MarkupLine($"Selected Worker: [green]{worker.Name}[/]");
        DateTime? startTime;
        DateTime? endTime;

        do
        {
            startTime = UserInput.GetValidDateTimeInput("Enter the start of the shift:");
            if (startTime == null)
            {
                AnsiConsole.Clear();
                return;
            }

            endTime = UserInput.GetValidDateTimeInput("Enter the end of the shift:");
            if (endTime == null)
            {
                AnsiConsole.Clear();
                return;
            }

            if (startTime >= endTime)
            {
                UserInput.ShowError("Start time must be earlier than end time.");
            }
        }
        while (startTime >= endTime);

        var shift = new Shift
        {
            WorkerId = worker.WorkerId,
            StartTime = startTime.Value,
            EndTime = endTime.Value
        };

        var existingShifts = await _client.GetShiftsAsync();

        if (existingShifts.Any(existing => existing.WorkerId == shift.WorkerId && existing.StartTime.Date == shift.StartTime.Date))
        {
            UserInput.ShowError("This worker already has a shift on that date.");
            return;
        }

        var createdShift = await _client.CreateShiftAsync(shift);

        if (createdShift != null)
        {
            UserInput.ShowSuccess($"Successfully created shift for worker {worker.Name} from {startTime.Value} to {endTime.Value}.");
        }
        else
        {
            UserInput.ShowError("Failed to create shift. Please try again.");
        }
    }

    private async Task ViewShiftsAsync()
    {
        var shifts = await _client.GetShiftsAsync();

        if (shifts.Count == 0)
        {
            UserInput.ShowWarning("No shifts available.");
            return;
        }

        Table table = new Table();
        table.AddColumn("Worker Name");
        table.AddColumn("Start Time");
        table.AddColumn("End Time");
        table.AddColumn("Duration");

        foreach (var shift in shifts)
        {
            var worker = await _client.GetWorkerByIdAsync(shift.WorkerId);
            string workerName = worker?.Name ?? "Unknown Worker";
            string duration = (shift.EndTime - shift.StartTime).ToString(@"hh\:mm");
            table.AddRow(workerName, shift.StartTime.ToString("g"), shift.EndTime.ToString("g"), duration);
        }

        AnsiConsole.Write(table);
        UserInput.PressAnyKeyToContinue();
    }

    private async Task UpdateShiftMenuAsync()
    {
        var shifts = await _client.GetShiftsAsync();
        var workers = await _client.GetWorkersAsync();

        if (!shifts.Any())
        {
            UserInput.ShowWarning("No shifts available to update.");
            return;
        }
        else if (!workers.Any())
        {
            UserInput.ShowWarning("No workers available to update.");
            return;
        }

        var shiftOptions = shifts.Join(workers, shift => shift.WorkerId, worker => worker.WorkerId, (shift, worker) => (Shift: shift, Worker: worker)).ToList();

        if (shiftOptions.Count == 0)
        {
            UserInput.ShowWarning("No valid shifts found.");
            return;
        }

        var selection = UserInput.GetOptionFromList("Select a shift to update:", shiftOptions, item => $"{item.Worker.Name} ({item.Shift.StartTime:g} to {item.Shift.EndTime:g})");

        var shift = selection.Shift;
        var selectedWorker = selection.Worker;
        DateTime newStartTime = shift.StartTime;
        DateTime newEndTime = shift.EndTime;

        bool finishedEditing = false;
        while (!finishedEditing)
        {
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine($"[cyan]Selected Shift: \nWorker: {selection.Worker.Name}, Shift Start: {shift.StartTime}, Shift End: {shift.StartTime}\n[/]");
            AnsiConsole.MarkupLine($"[cyan]Modified Shift: \nWorker: {selectedWorker.Name}, Shift Start: {newStartTime}, Shift End: {newEndTime}\n[/]");

            var input = UserInput.GetMenuOption<UpdateMenuOptions>("Select a field to modify:");
            switch (input)
            {
                case UpdateMenuOptions.ChangeWorkerName:
                    selectedWorker = UserInput.GetOptionFromList("Select a worker:", workers, worker => worker.Name);
                    break;
                case UpdateMenuOptions.ChangeShiftTime:
                    do
                    {
                        var start = UserInput.GetValidDateTimeInput("Enter the start of the shift:");
                        if (start == null)
                        {
                            break;
                        }

                        var end = UserInput.GetValidDateTimeInput("Enter the end of the shift:");
                        if (end == null)
                        {
                            break;
                        }

                        newStartTime = start.Value;
                        newEndTime = end.Value;

                        if (newStartTime >= newEndTime)
                        {
                            UserInput.ShowError("Start time must be earlier than end time.");
                        }
                    }
                    while (newStartTime >= newEndTime);
                    break;
                case UpdateMenuOptions.Confirm:
                    shift.WorkerId = selectedWorker.WorkerId;
                    shift.StartTime = newStartTime;
                    shift.EndTime = newEndTime;
                    finishedEditing = true;
                    break;
                case UpdateMenuOptions.Cancel:
                    AnsiConsole.Clear();
                    return;
            }
        }

        var existingShifts = await _client.GetShiftsAsync();

        if (existingShifts.Any(existing => existing.ShiftId != shift.ShiftId && existing.WorkerId == selectedWorker.WorkerId && existing.StartTime.Date == newStartTime.Date))
        {
            UserInput.ShowError("This worker already has a shift on that date.");
        }

        var updatedShift = await _client.UpdateShiftAsync(shift.ShiftId, shift);

        if (updatedShift != null)
        {
            UserInput.ShowSuccess($"Successfully updated shift for worker {selectedWorker.Name} from {newStartTime} to {newEndTime}.");
        }
        else
        {
            UserInput.ShowError("Failed to update shift. Please try again.");
        }
    }

    private async Task DeleteShiftMenuAsync()
    {
        var shifts = await _client.GetShiftsAsync();
        var workers = await _client.GetWorkersAsync();

        if (!shifts.Any())
        {
            UserInput.ShowWarning("No shifts available.");
            return;
        }
        else if (!workers.Any())
        {
            UserInput.ShowWarning("No workers available.");
            return;
        }

        foreach (var shift in shifts)
        {
            shift.Worker = workers.Find(w => w.WorkerId == shift.WorkerId);
            if (shift.Worker == null)
            {
                shift.Worker = new Worker { Name = "Unknown Worker" };
            }
        }

        var selectedShift = UserInput.GetOptionFromList("Select a shift to delete:", shifts, shift => $"{shift.Worker!.Name} ({shift.StartTime:g} to {shift.EndTime:g})");

        if (!UserInput.Confirm($"Delete shift for {selectedShift.Worker!.Name} from {selectedShift.StartTime:g} to {selectedShift.EndTime:g}?"))
        {
            UserInput.ShowWarning("Shift deletion cancelled.");
            return;
        }

        var result = await _client.DeleteShiftAsync(selectedShift.ShiftId);

        if (result)
        {
            UserInput.ShowSuccess($"Successfully deleted shift for worker {selectedShift.Worker!.Name} from {selectedShift.StartTime} to {selectedShift.EndTime}.");
        }
        else
        {
            UserInput.ShowError("Failed to delete shift. Please try again.");
        }
    }

    private async Task HandleWorkersMenuAsync()
    {
        while (true)
        {
            var workerMenuOption = UserInput.GetMenuOption<WorkerMenuOptions>("Select an option:");
            AnsiConsole.Clear();
            switch (workerMenuOption)
            {
                case WorkerMenuOptions.CreateWorker:
                    await CreateWorkerMenuAsync();
                    break;
                case WorkerMenuOptions.ViewWorkers:
                    await ViewWorkersAsync();
                    break;
                case WorkerMenuOptions.UpdateWorker:
                    await UpdateWorkerMenuAsync();
                    break;
                case WorkerMenuOptions.DeleteWorker:
                    await DeleteWorkerMenuAsync();
                    break;
                case WorkerMenuOptions.Back:
                    AnsiConsole.Clear();
                    return;
            }
        }
    }

    private async Task CreateWorkerMenuAsync()
    {
        var name = UserInput.GetValidNameInput("Enter the worker's name:");

        if (name is null)
        {
            AnsiConsole.Clear();
            return;
        }

        if (await _client.WorkerNameAlreadyExistsAsync(name))
        {
            UserInput.ShowError($"A worker named '{name}' already exists.");
            return;
        }

        var worker = await _client.CreateWorkerAsync(new Worker { Name = name });

        if (worker != null)
        {
            UserInput.ShowSuccess($"Successfully created worker {worker.Name}.");
        }
        else
        {
            UserInput.ShowError("Failed to create worker. Please try again.");
        }
    }

    private async Task ViewWorkersAsync()
    {
        var workers = await _client.GetWorkersAsync();

        if (!workers.Any())
        {
            UserInput.ShowWarning("No workers available.");
            return;
        }

        var table = new Table();
        table.AddColumn("Name");

        foreach (var worker in workers)
        {
            table.AddRow(worker.Name);
        }

        AnsiConsole.Write(table);
        UserInput.PressAnyKeyToContinue();
    }

    private async Task UpdateWorkerMenuAsync()
    {
        var workers = await _client.GetWorkersAsync();

        if (!workers.Any())
        {
            UserInput.ShowWarning("No workers available to update.");
            return;
        }

        var worker = UserInput.GetOptionFromList("Select a worker to update:", workers, worker => worker.Name);
        var name = UserInput.GetValidNameInput("Enter the new name:");

        if (name is null)
        {
            AnsiConsole.Clear();
            return;
        }

        if (await _client.WorkerNameAlreadyExistsAsync(name, worker.WorkerId))
        {
            UserInput.ShowError($"A worker named '{name}' already exists.");
            return;
        }

        var updatedWorker = await _client.UpdateWorkerAsync(worker.WorkerId, new Worker { WorkerId = worker.WorkerId, Name = name });

        if (updatedWorker != null)
        {
            UserInput.ShowSuccess($"Successfully updated worker to {updatedWorker.Name}.");
        }
        else
        {
            UserInput.ShowError("Failed to update worker. Please try again.");
        }
    }

    private async Task DeleteWorkerMenuAsync()
    {
        var workers = await _client.GetWorkersAsync();

        if (!workers.Any())
        {
            UserInput.ShowWarning("No workers available to delete.");
            return;
        }

        var worker = UserInput.GetOptionFromList("Select a worker to delete:", workers, worker => worker.Name);

        if (!UserInput.Confirm($"Delete worker {worker.Name}?"))
        {
            UserInput.ShowWarning("Worker deletion cancelled.");
            return;
        }

        var deleted = await _client.DeleteWorkerAsync(worker.WorkerId);

        if (deleted)
        {
            UserInput.ShowSuccess($"Successfully deleted worker {worker.Name}.");
        }
        else
        {
            UserInput.ShowError("Failed to delete worker. It may not exist or may still have shifts.");
        }
    }
}
