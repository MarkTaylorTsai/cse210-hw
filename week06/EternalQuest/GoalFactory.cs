namespace Cse210.Week06.EternalQuest;

/// <summary>Turns a saved line back into the right kind of goal.</summary>
public static class GoalFactory
{
    /// <exception cref="FormatException">The line is not a valid saved goal.</exception>
    public static Goal FromStringRepresentation(string line)
    {
        string[] typeParts = line.Split(':', 2);
        if (typeParts.Length != 2)
        {
            throw new FormatException($"Missing goal type in line: {line}");
        }

        string type = typeParts[0].Trim();
        string[] parts = typeParts[1].Split('|');

        try
        {
            return type switch
            {
                "SimpleGoal" when parts.Length == 4 =>
                    new SimpleGoal(parts[0], parts[1], int.Parse(parts[2]), bool.Parse(parts[3])),
                "EternalGoal" when parts.Length == 3 =>
                    new EternalGoal(parts[0], parts[1], int.Parse(parts[2])),
                "ChecklistGoal" when parts.Length == 6 =>
                    new ChecklistGoal(
                        parts[0],
                        parts[1],
                        int.Parse(parts[2]),
                        target: int.Parse(parts[4]),
                        bonus: int.Parse(parts[3]),
                        amountCompleted: int.Parse(parts[5])),
                _ => throw new FormatException($"Unknown or incomplete goal: {line}"),
            };
        }
        catch (OverflowException ex)
        {
            throw new FormatException($"Number too large in line: {line}", ex);
        }
    }
}
