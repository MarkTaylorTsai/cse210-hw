using Cse210.Common;

namespace Cse210.Week01.Exercise5;

internal static class Program
{
    private static void Main()
    {
        DisplayWelcome();

        string name = PromptUserName();
        int number = PromptUserNumber();

        long squaredNumber = MathFunctions.SquareNumber(number);

        DisplayResult(name, squaredNumber);
    }

    private static void DisplayWelcome() => Console.WriteLine("Welcome to the program!");

    private static string PromptUserName() => ConsoleInput.ReadLine("Please enter your name: ").Trim();

    private static int PromptUserNumber() => ConsoleInput.ReadInt("Please enter your favorite number: ");

    private static void DisplayResult(string name, long square) =>
        Console.WriteLine($"{name}, the square of your number is {square}");
}
