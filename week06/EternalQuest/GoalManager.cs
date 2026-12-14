using Cse210.Common;

namespace Cse210.Week06.EternalQuest;

public class GoalManager
{
    private readonly List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public int GetScore()
    {
        return _score;
    }

    public IReadOnlyList<Goal> GetGoals()
    {
        return _goals;
    }

    public void AddGoal(Goal goal)
    {
        _goals.Add(goal);
    }

    public void Start()
    {
        string choice = "";

        while (choice != "6")
        {
            DisplayPlayerInfo();

            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");

            choice = ConsoleInput.ReadLine("Select a choice from the menu: ").Trim();

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoalDetails();
                    break;
                case "3":
                    SaveGoals();
                    break;
                case "4":
                    LoadGoals();
                    break;
                case "5":
                    RecordEvent();
                    break;
                case "6":
                    Console.WriteLine("Goodbye!");
                    break;
                default:
                    Console.WriteLine("Please enter a valid option.");
                    break;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine();
        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine();
    }

    public void CreateGoal()
    {
        Console.WriteLine();
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");

        int type = ConsoleInput.ReadInt("Which type of goal would you like to create? ", 1, 3);
        string name = ReadText("What is the name of your goal? ");
        string description = ReadText("What is a short description of it? ");
        int points = ConsoleInput.ReadInt("What is the amount of points associated with this goal? ", 0, 1_000_000);

        if (type == 1)
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (type == 2)
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else
        {
            int target = ConsoleInput.ReadInt("How many times does this goal need to be accomplished for a bonus? ", 1, 10_000);
            int bonus = ConsoleInput.ReadInt("What is the bonus for accomplishing it that many times? ", 0, 1_000_000);
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
    }

    public void ListGoalDetails()
    {
        Console.WriteLine();
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals yet. Create one first.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Goal goal = _goals[i];
            string checkbox = goal.IsComplete() ? "[X]" : "[ ]";
            Console.WriteLine($"{i + 1}. {checkbox} {goal.GetDetailsString()}");
        }

        Console.WriteLine();
    }

    public void RecordEvent()
    {
        Console.WriteLine();
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals yet. Create one first.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetShortName()}");
        }

        int choice = ConsoleInput.ReadInt("Which goal did you accomplish? ", 1, _goals.Count);
        int pointsEarned = RecordEvent(choice - 1);

        Console.WriteLine();
        if (pointsEarned == 0 && _goals[choice - 1].IsComplete())
        {
            Console.WriteLine("That goal has already been completed.");
            return;
        }

        Console.WriteLine($"Congratulations! You have earned {pointsEarned} points!");
        Console.WriteLine($"You now have {_score} points.");
    }

    /// <summary>
    /// Records progress on the goal at <paramref name="index"/> and returns the
    /// points earned (including any checklist bonus). Completed goals earn nothing.
    /// </summary>
    public int RecordEvent(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, _goals.Count);

        Goal goal = _goals[index];
        if (goal.IsComplete())
        {
            return 0;
        }

        goal.RecordEvent();
        int pointsEarned = goal.GetPoints();

        if (goal is ChecklistGoal checklistGoal && checklistGoal.IsComplete())
        {
            pointsEarned += checklistGoal.GetBonus();
        }

        _score += pointsEarned;
        return pointsEarned;
    }

    public void SaveGoals()
    {
        string filename = ConsoleInput.ReadLine("What is the filename for the goal file? ").Trim();
        try
        {
            Save(filename);
            Console.WriteLine("Goals saved successfully.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            Console.WriteLine($"Could not save the goals: {ex.Message}");
        }
    }

    public void LoadGoals()
    {
        string filename = ConsoleInput.ReadLine("What is the filename for the goal file? ").Trim();
        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        try
        {
            Load(filename);
            Console.WriteLine("Goals loaded successfully.");
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Could not read the goal file: {ex.Message}");
        }
    }

    /// <summary>Writes the score on the first line and one goal per line after it.</summary>
    public void Save(string filename)
    {
        var lines = new List<string> { _score.ToString(System.Globalization.CultureInfo.InvariantCulture) };
        lines.AddRange(_goals.Select(goal => goal.GetStringRepresentation()));
        File.WriteAllLines(filename, lines);
    }

    /// <summary>Replaces the score and goals with the contents of a saved file.</summary>
    /// <exception cref="FormatException">The file is not a valid goal file.</exception>
    public void Load(string filename)
    {
        string[] lines = File.ReadAllLines(filename);
        if (lines.Length == 0 || !int.TryParse(lines[0], out int score))
        {
            throw new FormatException("The first line must be the score.");
        }

        var goals = lines.Skip(1)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(GoalFactory.FromStringRepresentation)
            .ToList();

        _score = score;
        _goals.Clear();
        _goals.AddRange(goals);
    }

    private static string ReadText(string prompt)
    {
        while (true)
        {
            // The save format uses '|' and ':' as separators, so keep them out of names.
            string text = ConsoleInput.ReadLine(prompt).Trim().Replace('|', '/');
            if (text.Length > 0)
            {
                return text;
            }

            Console.WriteLine("Please enter some text.");
        }
    }
}
