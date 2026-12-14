namespace Cse210.Week01.Exercise4;

/// <summary>Summary statistics for a non-empty list of numbers.</summary>
public sealed class NumberStats
{
    private readonly List<int> _numbers;

    public NumberStats(IEnumerable<int> numbers)
    {
        ArgumentNullException.ThrowIfNull(numbers);
        _numbers = numbers.ToList();
        if (_numbers.Count == 0)
        {
            throw new ArgumentException("At least one number is required.", nameof(numbers));
        }
    }

    public long Sum => _numbers.Sum(n => (long)n);

    public double Average => (double)Sum / _numbers.Count;

    public int Largest => _numbers.Max();

    /// <summary>The smallest number greater than zero, or null when there is none.</summary>
    public int? SmallestPositive => _numbers.Where(n => n > 0).Select(n => (int?)n).Min();

    public IReadOnlyList<int> Sorted => _numbers.Order().ToList();
}
