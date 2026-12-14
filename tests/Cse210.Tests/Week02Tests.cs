using Cse210.Week02.Journal;
using Cse210.Week02.Resumes;

namespace Cse210.Tests;

public class Week02Tests
{
    [Fact]
    public void Journal_SaveAndLoad_RoundTripsEntries()
    {
        string path = Path.GetTempFileName();
        try
        {
            var journal = new Journal();
            journal.AddEntry(new Entry { _date = "1/2/2026", _promptText = "What did you learn today?", _entryText = "C# | classes" });
            journal.AddEntry(new Entry { _date = "1/3/2026", _promptText = "Best part?", _entryText = "Line one\nline two" });
            journal.SaveToFile(path);

            var loaded = new Journal();
            Assert.True(loaded.LoadFromFile(path));

            Assert.Equal(2, loaded._entries.Count);
            Assert.Equal("1/2/2026", loaded._entries[0]._date);
            Assert.Equal("What did you learn today?", loaded._entries[0]._promptText);
            Assert.Equal("C# | classes", loaded._entries[0]._entryText);
            Assert.Equal("Line one line two", loaded._entries[1]._entryText);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Journal_LoadMissingFile_KeepsEntriesAndReturnsFalse()
    {
        var journal = new Journal();
        journal.AddEntry(new Entry { _date = "d", _promptText = "p", _entryText = "e" });

        Assert.False(journal.LoadFromFile(Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt")));
        Assert.Single(journal._entries);
    }

    [Fact]
    public void Journal_FromLine_IgnoresMalformedLines()
    {
        Assert.Null(Journal.FromLine("no separators here"));
    }

    [Fact]
    public void PromptGenerator_ReturnsOneOfItsPrompts()
    {
        var generator = new PromptGenerator();
        generator._prompts.AddRange(new[] { "a", "b", "c" });

        Assert.Contains(generator.GetRandomPrompt(), generator._prompts);
    }

    [Fact]
    public void PromptGenerator_WithoutPrompts_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => new PromptGenerator().GetRandomPrompt());
    }

    [Fact]
    public void Job_DisplayText_ShowsTitleCompanyAndYears()
    {
        var job = new Job { _jobTitle = "Software Engineer", _company = "Microsoft", _startYear = 2019, _endYear = 2022 };

        Assert.Equal("Software Engineer (Microsoft) 2019-2022", job.GetDisplayText());
    }
}
