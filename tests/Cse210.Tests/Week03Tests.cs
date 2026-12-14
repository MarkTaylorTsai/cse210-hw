using Cse210.Week03.Fractions;
using Cse210.Week03.ScriptureMemorizer;

namespace Cse210.Tests;

public class Week03Tests
{
    [Fact]
    public void Fraction_Constructors_SetTopAndBottom()
    {
        Assert.Equal("1/1", new Fraction().GetFractionString());
        Assert.Equal("5/1", new Fraction(5).GetFractionString());
        Assert.Equal("3/4", new Fraction(3, 4).GetFractionString());
        Assert.Equal(0.75, new Fraction(3, 4).GetDecimalValue());
    }

    [Fact]
    public void Fraction_SettersChangeValue()
    {
        var fraction = new Fraction();
        fraction.SetTop(1);
        fraction.SetBottom(3);

        Assert.Equal(1, fraction.GetTop());
        Assert.Equal(3, fraction.GetBottom());
        Assert.Equal(1.0 / 3, fraction.GetDecimalValue(), 10);
    }

    [Fact]
    public void Fraction_RejectsZeroBottom()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fraction(1, 0));
    }

    [Theory]
    [InlineData(5, 5, "Proverbs 3:5")]
    [InlineData(5, 6, "Proverbs 3:5-6")]
    public void Reference_FormatsSingleVerseAndRange(int start, int end, string expected)
    {
        Assert.Equal(expected, new Reference("Proverbs", 3, start, end).GetDisplayText());
    }

    [Fact]
    public void Word_HiddenText_KeepsPunctuation()
    {
        var word = new Word("heart;");
        word.Hide();

        Assert.Equal("_____;", word.GetDisplayText());
        word.Show();
        Assert.Equal("heart;", word.GetDisplayText());
    }

    [Fact]
    public void Scripture_HidesOnlyVisibleWords_UntilAllHidden()
    {
        var scripture = new Scripture(new Reference("John", 3, 16), "For God so loved the world", new Random(42));

        scripture.HideRandomWords(3);
        Assert.Equal(3, CountHidden(scripture));

        scripture.HideRandomWords(3);
        Assert.True(scripture.IsCompletelyHidden());

        scripture.HideRandomWords(3);
        Assert.Equal("John 3:16 ___ ___ __ _____ ___ _____", scripture.GetDisplayText());
    }

    private static int CountHidden(Scripture scripture) =>
        scripture.GetDisplayText().Split(' ').Count(part => part.Length > 0 && part.All(c => c == '_'));
}
