using Cse210.Common;

namespace Cse210.Week01.Exercise3;

internal static class Program
{
    private static void Main()
    {
        string playAgain = "yes";
        while (playAgain.Equals("yes", StringComparison.OrdinalIgnoreCase))
        {
            int magicNumber = Random.Shared.Next(GuessingGame.Min, GuessingGame.Max + 1);
            int guesses = 0;
            GuessResult result;

            do
            {
                int guess = ConsoleInput.ReadInt("What is your guess? ", GuessingGame.Min, GuessingGame.Max);
                guesses++;
                result = GuessingGame.Evaluate(guess, magicNumber);
                Console.WriteLine(GuessingGame.Describe(result));
            }
            while (result != GuessResult.Correct);

            Console.WriteLine($"It took you {guesses} {(guesses == 1 ? "guess" : "guesses")}.");
            playAgain = ConsoleInput.ReadLine("Do you want to play again? (yes/no) ").Trim();
        }
    }
}
