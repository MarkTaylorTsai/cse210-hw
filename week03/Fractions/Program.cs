namespace Cse210.Week03.Fractions;

internal static class Program
{
    private static void Main()
    {
        Fraction[] fractions =
        {
            new Fraction(),
            new Fraction(5),
            new Fraction(3, 4),
            new Fraction(1, 3),
        };

        foreach (Fraction fraction in fractions)
        {
            Console.WriteLine(fraction.GetFractionString());
            Console.WriteLine(fraction.GetDecimalValue());
        }

        // Getters and setters change the value after construction.
        Fraction changed = new Fraction();
        changed.SetTop(7);
        changed.SetBottom(8);
        Console.WriteLine($"{changed.GetTop()}/{changed.GetBottom()} = {changed.GetDecimalValue()}");
    }
}
