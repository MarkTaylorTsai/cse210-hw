using Cse210.Common;

namespace Cse210.Week01.Exercise4;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("Enter a list of numbers, type 0 when finished.");

        var numbers = new List<int>();
        int number = ConsoleInput.ReadInt("Enter number: ");
        while (number != 0)
        {
            numbers.Add(number);
            number = ConsoleInput.ReadInt("Enter number: ");
        }

        if (numbers.Count == 0)
        {
            Console.WriteLine("No numbers were entered.");
            return;
        }

        var stats = new NumberStats(numbers);
        Console.WriteLine($"The sum is: {stats.Sum}");
        Console.WriteLine($"The average is: {stats.Average:0.###}");
        Console.WriteLine($"The largest number is: {stats.Largest}");

        if (stats.SmallestPositive is int smallestPositive)
        {
            Console.WriteLine($"The smallest positive number is: {smallestPositive}");
        }

        Console.WriteLine("The sorted list is:");
        foreach (int value in stats.Sorted)
        {
            Console.WriteLine(value);
        }
    }
}
