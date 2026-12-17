using System.Globalization;

namespace ShitfsLogger.Console.Helpers;

internal static class Validation
{
    public static bool IsNameValid(string input) =>
        !string.IsNullOrWhiteSpace(input) && input.Trim().All(c => char.IsLetter(c) || c == ' ');

    public static bool IsDateValid(string input) =>
        DateOnly.TryParseExact(input, "dd-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);

    public static bool IsTimeValid(string input) => 
        TimeOnly.TryParseExact(input, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);

    public static bool IsDateTimeValid(string date, string time) =>
        IsDateValid(date) && IsTimeValid(time);
}
