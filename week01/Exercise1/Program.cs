using Cse210.Common;

namespace Cse210.Week01.Exercise1;

internal static class Program
{
    private static void Main()
    {
        string firstName = ConsoleInput.ReadLine("What is your first name? ").Trim();
        string lastName = ConsoleInput.ReadLine("What is your last name? ").Trim();
        Console.WriteLine();
        Console.WriteLine(NameFormatter.BondStyle(firstName, lastName));
    }
}
