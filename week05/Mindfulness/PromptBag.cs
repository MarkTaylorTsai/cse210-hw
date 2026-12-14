namespace Cse210.Week05.Mindfulness;

/// <summary>
/// Hands out items in random order without repeating any until every item has
/// been used once (a "shuffle bag").
/// </summary>
public class PromptBag
{
    private readonly List<string> _items;
    private readonly List<string> _remaining = new List<string>();
    private readonly Random _random;

    public PromptBag(IEnumerable<string> items, Random? random = null)
    {
        _items = items.ToList();
        if (_items.Count == 0)
        {
            throw new ArgumentException("At least one item is required.", nameof(items));
        }

        _random = random ?? Random.Shared;
    }

    public int Count => _items.Count;

    public string Next()
    {
        if (_remaining.Count == 0)
        {
            _remaining.AddRange(_items);
        }

        int index = _random.Next(_remaining.Count);
        string item = _remaining[index];
        _remaining.RemoveAt(index);
        return item;
    }
}
