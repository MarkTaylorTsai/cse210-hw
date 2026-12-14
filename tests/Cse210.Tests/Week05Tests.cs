using Cse210.Week05.Homework;
using Cse210.Week05.Mindfulness;

namespace Cse210.Tests;

public class Week05Tests
{
    [Fact]
    public void Assignment_Summary_ShowsStudentAndTopic()
    {
        Assert.Equal("Samuel Bennett - Multiplication", new Assignment("Samuel Bennett", "Multiplication").GetSummary());
    }

    [Fact]
    public void MathAssignment_InheritsSummary_AndListsHomework()
    {
        var math = new MathAssignment("Roberto Rodriguez", "Fractions", "7.3", "8-19");

        Assert.Equal("Roberto Rodriguez - Fractions", math.GetSummary());
        Assert.Equal("Section 7.3 Problems 8-19", math.GetHomeworkList());
    }

    [Fact]
    public void WritingAssignment_UsesStudentNameFromBaseClass()
    {
        var writing = new WritingAssignment("Mary Waters", "European History", "The Causes of World War II");

        Assert.Equal("The Causes of World War II by Mary Waters", writing.GetWritingInformation());
    }

    [Fact]
    public void PromptBag_DoesNotRepeatUntilAllItemsUsed()
    {
        var items = new[] { "a", "b", "c", "d" };
        var bag = new PromptBag(items, new Random(1));

        var firstRound = Enumerable.Range(0, items.Length).Select(_ => bag.Next()).ToList();
        Assert.Equal(items.OrderBy(x => x), firstRound.OrderBy(x => x));

        Assert.Contains(bag.Next(), items);
    }

    [Fact]
    public void ReflectingActivity_QuestionsAreAllDifferentInOneSession()
    {
        var activity = new ReflectingActivity();
        var questions = Enumerable.Range(0, 9).Select(_ => activity.GetRandomQuestion()).ToList();

        Assert.Equal(9, questions.Distinct().Count());
        Assert.Equal("Reflecting Activity", activity.GetName());
    }
}
