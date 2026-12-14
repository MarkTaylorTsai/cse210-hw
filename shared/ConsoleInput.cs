namespace Cse210.Common;

/// <summary>
/// Small helpers for reading user input safely from the console.
/// Invalid numbers are re-prompted instead of crashing the program, and the
/// program exits cleanly when standard input ends (for example when input is piped).
/// </summary>
internal static class ConsoleInput
{
    /// <summary>Reads a line of text. Exits the program when input has ended.</summary>
    public static string ReadLine(string? prompt = null)
    {
        if (prompt is not null)
        {
            Console.Write(prompt);
        }

        string? line = Console.ReadLine();
        if (line is null)
        {
            Console.WriteLine();
            Environment.Exit(0);
        }

        return line;
    }

    /// <summary>Reads a whole number, asking again until the input is valid and within range.</summary>
    public static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            string text = ReadLine(prompt).Trim();
            if (int.TryParse(text, out int value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine(min == int.MinValue && max == int.MaxValue
                ? "Please enter a whole number."
                : $"Please enter a whole number from {min} to {max}.");
        }
    }

    /// <summary>Clears the console when it is attached to a terminal.</summary>
    public static void Clear()
    {
        if (Console.IsOutputRedirected)
        {
            return;
        }

        try
        {
            Console.Clear();
        }
        catch (IOException)
        {
            // Some terminals do not support clearing; keep going.
        }
    }
}
