namespace Cse210.Week02.Journal;

public class Journal
{
    /// <summary>Separates the date, prompt and response on each saved line.</summary>
    public const string Separator = " | ";

    public List<Entry> _entries = new List<Entry>();

    public void AddEntry(Entry entry)
    {
        _entries.Add(entry);
    }

    public void DisplayAll()
    {
        if (_entries.Count == 0)
        {
            Console.WriteLine("The journal is empty.");
            Console.WriteLine();
            return;
        }

        foreach (Entry entry in _entries)
        {
            entry.Display();
        }
    }

    public void SaveToFile(string filename)
    {
        using StreamWriter outputFile = new StreamWriter(filename);
        foreach (Entry entry in _entries)
        {
            outputFile.WriteLine(ToLine(entry));
        }
    }

    /// <summary>
    /// Replaces the current entries with the ones in <paramref name="filename"/>.
    /// Returns false (and keeps the current entries) when the file does not exist.
    /// </summary>
    public bool LoadFromFile(string filename)
    {
        if (!File.Exists(filename))
        {
            return false;
        }

        _entries.Clear();
        foreach (string line in File.ReadLines(filename))
        {
            Entry? entry = FromLine(line);
            if (entry is not null)
            {
                _entries.Add(entry);
            }
        }

        return true;
    }

    public static string ToLine(Entry entry)
    {
        // Line breaks inside a response would split the record, so keep it on one line.
        string response = entry._entryText.ReplaceLineEndings(" ");
        return string.Join(Separator, entry._date, entry._promptText, response);
    }

    public static Entry? FromLine(string line)
    {
        // Only split twice: the response itself may contain the separator character.
        string[] parts = line.Split('|', 3);
        if (parts.Length != 3)
        {
            return null;
        }

        return new Entry
        {
            _date = parts[0].Trim(),
            _promptText = parts[1].Trim(),
            _entryText = parts[2].Trim(),
        };
    }
}
