using Spectre.Console;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;

namespace ShitfsLogger.Console.Helpers;

internal static class UserInput
{
    public static T GetMenuOption<T>(string prompt) where T : struct, Enum =>
        AnsiConsole.Prompt(
            new SelectionPrompt<T>()
            .Title(prompt)
            .AddChoices(Enum.GetValues<T>())
            .UseConverter(option => typeof(T).GetField(option.ToString())?.GetCustomAttribute<DescriptionAttribute>()?.Description ?? option.ToString()));

    public static T GetOptionFromList<T>(string prompt, List<T> options, Func<T, string> displayText) where T : notnull
    {
        return AnsiConsole.Prompt(
            new SelectionPrompt<T>()
            .Title(prompt)
            .AddChoices(options)
            .UseConverter(displayText));
    }

    public static string? GetValidNameInput(string prompt) => GetValidInput(prompt, Validation.IsNameValid, "Name must contain letters only.");

    public static DateTime? GetValidDateTimeInput(string prompt)
    {
        AnsiConsole.MarkupLine($"{prompt}");

        var dateInput = GetValidInput($"Enter date (dd-MM)", Validation.IsDateValid, "Enter a valid date in dd-MM format.");

        if (dateInput is null)
            return null;

        var timeInput = GetValidInput($"Enter time (HH:mm)", Validation.IsTimeValid, "Enter a valid time in HH:mm format.");

        if (timeInput is null)
            return null;

        var date = DateTime.ParseExact(dateInput, "dd-MM", CultureInfo.InvariantCulture);
        var time = TimeOnly.ParseExact(timeInput, "HH:mm", CultureInfo.InvariantCulture);

        return date.Date.Add(time.ToTimeSpan());
    }

    private static string? GetValidInput(string prompt, Func<string, bool> isValid, string errorMessage)
    {
        while (true)
        {
            var input = AnsiConsole.Ask<string>($"{prompt} (type 'back' to cancel)");

            if (string.Equals(input.Trim(), "back", StringComparison.OrdinalIgnoreCase))
                return null;

            if (isValid(input))
                return input.Trim();

            ShowError(errorMessage, false);
        }
    }

    public static void ShowError(string message, bool clearConsole = true)
    {
        if (clearConsole)
        {
            AnsiConsole.Clear();
        }
        AnsiConsole.MarkupLine($"[red]{Markup.Escape(message)}[/]");
    }

    public static void ShowWarning(string message)
    {
        AnsiConsole.Clear();
        AnsiConsole.MarkupLine($"[yellow]{Markup.Escape(message)}[/]");
    }

    public static void ShowSuccess(string message)
    {
        AnsiConsole.Clear();
        AnsiConsole.MarkupLine($"[green]{Markup.Escape(message)}[/]");
    }

    public static void PressAnyKeyToContinue()
    {
        AnsiConsole.WriteLine("Press any key to continue");
        AnsiConsole.Console.Input.ReadKey(false);
        AnsiConsole.Clear();
    }

    public static bool Confirm(string prompt) => AnsiConsole.Confirm(Markup.Escape(prompt));
}
