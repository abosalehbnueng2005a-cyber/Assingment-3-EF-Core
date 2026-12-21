using System.Globalization;
using System.Text.RegularExpressions;

namespace NationalBank.Helpers;

/// <summary>Input/output helpers. Every Read* method loops until the input is valid,
/// so bad input never crashes the app.</summary>
public static class ConsoleHelper
{
    private const int LabelWidth = 14;

    public static void Success(string msg) => Write(msg, ConsoleColor.Green);
    public static void Info(string msg)    => Write(msg, ConsoleColor.Cyan);
    public static void Error(string msg)   => Write("  ! " + msg, ConsoleColor.Red);

    private static void Write(string msg, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(msg);
        Console.ResetColor();
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to return to the menu...");
        Console.ReadKey(true);
    }

    private static string Prompt(string label)
    {
        Console.Write($"{label.PadRight(LabelWidth)}: ");
        return (Console.ReadLine() ?? string.Empty).Trim();
    }

    public static string ReadRequired(string label, int maxLength = 100)
    {
        while (true)
        {
            var s = Prompt(label);
            if (s.Length == 0) { Error($"{label} cannot be empty."); continue; }
            if (s.Length > maxLength) { Error($"{label} must be at most {maxLength} characters."); continue; }
            return s;
        }
    }

    public static string ReadMatching(string label, Regex pattern, string errorMessage)
    {
        while (true)
        {
            var s = Prompt(label);
            if (pattern.IsMatch(s)) return s;
            Error(errorMessage);
        }
    }

    public static int ReadInt(string label)
    {
        while (true)
        {
            var s = Prompt(label);
            if (int.TryParse(s, out var n) && n > 0) return n;
            Error("Please enter a valid positive number.");
        }
    }

    public static DateTime ReadPastDate(string label)
    {
        while (true)
        {
            var s = Prompt(label);
            if (DateTime.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
            {
                if (d.Date >= DateTime.Today) { Error("Date of birth must be in the past."); continue; }
                if (d.Year < 1900)            { Error("Date of birth is too far in the past."); continue; }
                return d.Date;
            }
            Error("Invalid date. Use the format yyyy-MM-dd (example: 2000-01-25).");
        }
    }

    /// <summary>Shows a numbered list built from an enum and returns the chosen value.</summary>
    public static T ReadEnum<T>(string title) where T : struct, Enum
    {
        var values = Enum.GetValues<T>();
        Console.WriteLine($"{title}:");
        foreach (var v in values)
            Console.WriteLine($"    {Convert.ToInt32(v)}) {v}");

        while (true)
        {
            Console.Write("  Choice: ");
            var s = (Console.ReadLine() ?? "").Trim();
            if (int.TryParse(s, out var n) && Enum.IsDefined(typeof(T), n))
                return (T)Enum.ToObject(typeof(T), n);
            Error($"Please choose a number between {Convert.ToInt32(values.First())} and {Convert.ToInt32(values.Last())}.");
        }
    }
}
