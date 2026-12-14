using Cse210.Week01.Exercise1;
using Cse210.Week01.Exercise2;
using Cse210.Week01.Exercise3;
using Cse210.Week01.Exercise4;
using Cse210.Week01.Exercise5;

namespace Cse210.Tests;

public class Week01Tests
{
    [Fact]
    public void NameFormatter_UsesLastNameFirst()
    {
        Assert.Equal("Your name is Bond, James Bond.", NameFormatter.BondStyle("James", "Bond"));
    }

    [Theory]
    [InlineData(100, "A")]
    [InlineData(95, "A")]
    [InlineData(90, "A-")]
    [InlineData(89, "B+")]
    [InlineData(85, "B")]
    [InlineData(80, "B-")]
    [InlineData(77, "C+")]
    [InlineData(70, "C-")]
    [InlineData(65, "D")]
    [InlineData(59, "F")]
    [InlineData(0, "F")]
    public void GradeCalculator_ReturnsLetterWithSign(int percentage, string expected)
    {
        Assert.Equal(expected, GradeCalculator.GetLetterGrade(percentage));
    }

    [Theory]
    [InlineData(70, true)]
    [InlineData(69, false)]
    public void GradeCalculator_PassesAtSeventyPercent(int percentage, bool expected)
    {
        Assert.Equal(expected, GradeCalculator.HasPassed(percentage));
    }

    [Theory]
    [InlineData(10, 50, GuessResult.Higher)]
    [InlineData(80, 50, GuessResult.Lower)]
    [InlineData(50, 50, GuessResult.Correct)]
    public void GuessingGame_TellsPlayerWhichWayToGo(int guess, int magic, GuessResult expected)
    {
        Assert.Equal(expected, GuessingGame.Evaluate(guess, magic));
    }

    [Fact]
    public void NumberStats_ComputesSumAverageLargestAndSorted()
    {
        var stats = new NumberStats(new[] { 7, -3, 12, 4 });

        Assert.Equal(20, stats.Sum);
        Assert.Equal(5.0, stats.Average, 3);
        Assert.Equal(12, stats.Largest);
        Assert.Equal(4, stats.SmallestPositive);
        Assert.Equal(new[] { -3, 4, 7, 12 }, stats.Sorted);
    }

    [Fact]
    public void NumberStats_HandlesAllNegativeNumbers()
    {
        var stats = new NumberStats(new[] { -5, -2 });

        Assert.Equal(-2, stats.Largest);
        Assert.Null(stats.SmallestPositive);
    }

    [Fact]
    public void NumberStats_RejectsEmptyList()
    {
        Assert.Throws<ArgumentException>(() => new NumberStats(Array.Empty<int>()));
    }

    [Fact]
    public void SquareNumber_DoesNotOverflow()
    {
        Assert.Equal(49, MathFunctions.SquareNumber(-7));
        Assert.Equal(4_611_686_014_132_420_609L, MathFunctions.SquareNumber(int.MaxValue));
    }
}
