namespace Cse210.Week01.Exercise3;

public enum GuessResult
{
    Higher,
    Lower,
    Correct,
}

public static class GuessingGame
{
    public const int Min = 1;
    public const int Max = 100;

    /// <summary>Tells the player which way to go from their guess.</summary>
    public static GuessResult Evaluate(int guess, int magicNumber)
    {
        if (guess < magicNumber)
        {
            return GuessResult.Higher;
        }

        return guess > magicNumber ? GuessResult.Lower : GuessResult.Correct;
    }

    public static string Describe(GuessResult result) => result switch
    {
        GuessResult.Higher => "Higher",
        GuessResult.Lower => "Lower",
        _ => "You guessed it!",
    };
}
