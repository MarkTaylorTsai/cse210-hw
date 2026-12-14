using Cse210.Common;

namespace Cse210.Week01.Exercise2;

internal static class Program
{
    private static void Main()
    {
        int percentage = ConsoleInput.ReadInt("What is your grade percentage? ", 0, 100);

        Console.WriteLine($"Your grade is {GradeCalculator.GetLetterGrade(percentage)}.");
        Console.WriteLine(GradeCalculator.HasPassed(percentage)
            ? "Congratulations! You passed the course."
            : "Keep working hard. You can do better next time.");
    }
}
