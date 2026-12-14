namespace Cse210.Week01.Exercise2;

public static class GradeCalculator
{
    public const int PassingPercentage = 70;

    /// <summary>Returns the letter (A, B, C, D or F) for a percentage.</summary>
    public static string GetLetter(int percentage) => percentage switch
    {
        >= 90 => "A",
        >= 80 => "B",
        >= 70 => "C",
        >= 60 => "D",
        _ => "F",
    };

    /// <summary>
    /// Returns "+" or "-" for the last digit of a percentage (stretch challenge).
    /// There is no A+, and F never gets a sign.
    /// </summary>
    public static string GetSign(int percentage)
    {
        string letter = GetLetter(percentage);
        if (letter == "F")
        {
            return "";
        }

        int lastDigit = percentage % 10;
        if (lastDigit >= 7 && letter != "A" && percentage < 100)
        {
            return "+";
        }

        return lastDigit < 3 && percentage < 100 ? "-" : "";
    }

    /// <summary>Returns the letter with its sign, for example "B+".</summary>
    public static string GetLetterGrade(int percentage) => GetLetter(percentage) + GetSign(percentage);

    public static bool HasPassed(int percentage) => percentage >= PassingPercentage;
}
