using Cse210.Week06.EternalQuest;
using Cse210.Week06.Shapes;

namespace Cse210.Tests;

public class Week06Tests
{
    [Fact]
    public void Shapes_ComputeAreasPolymorphically()
    {
        var shapes = new List<Shape> { new Square("Red", 5), new Rectangle("Blue", 4, 6), new Circle("Green", 3) };

        Assert.Equal(new[] { 25.0, 24.0, Math.PI * 9 }, shapes.Select(s => s.GetArea()));
        Assert.Equal("Red", shapes[0].GetColor());
    }

    [Fact]
    public void SimpleGoal_AwardsPointsOnce()
    {
        var manager = new GoalManager();
        manager.AddGoal(new SimpleGoal("Marathon", "Run a marathon", 1000));

        Assert.Equal(1000, manager.RecordEvent(0));
        Assert.Equal(0, manager.RecordEvent(0));
        Assert.Equal(1000, manager.GetScore());
    }

    [Fact]
    public void EternalGoal_AwardsPointsEveryTime()
    {
        var manager = new GoalManager();
        manager.AddGoal(new EternalGoal("Scriptures", "Read scriptures", 100));

        manager.RecordEvent(0);
        manager.RecordEvent(0);

        Assert.Equal(200, manager.GetScore());
        Assert.False(manager.GetGoals()[0].IsComplete());
    }

    [Fact]
    public void ChecklistGoal_AddsBonusWhenTargetReached()
    {
        var manager = new GoalManager();
        manager.AddGoal(new ChecklistGoal("Temple", "Attend the temple", 50, target: 3, bonus: 500));

        Assert.Equal(50, manager.RecordEvent(0));
        Assert.Equal(50, manager.RecordEvent(0));
        Assert.Equal(550, manager.RecordEvent(0));
        Assert.Equal(0, manager.RecordEvent(0));
        Assert.Equal(650, manager.GetScore());
        Assert.Contains("Currently completed: 3/3", manager.GetGoals()[0].GetDetailsString());
    }

    [Fact]
    public void GoalManager_SaveAndLoad_RoundTripsScoreAndGoals()
    {
        string path = Path.GetTempFileName();
        try
        {
            var manager = new GoalManager();
            manager.AddGoal(new SimpleGoal("Marathon", "Run a marathon", 1000));
            manager.AddGoal(new EternalGoal("Scriptures", "Read scriptures", 100));
            manager.AddGoal(new ChecklistGoal("Temple", "Attend the temple", 50, 3, 500));
            manager.RecordEvent(0);
            manager.RecordEvent(2);
            manager.Save(path);

            var loaded = new GoalManager();
            loaded.Load(path);

            Assert.Equal(1050, loaded.GetScore());
            Assert.Equal(3, loaded.GetGoals().Count);
            Assert.True(loaded.GetGoals()[0].IsComplete());
            Assert.IsType<EternalGoal>(loaded.GetGoals()[1]);
            var checklist = Assert.IsType<ChecklistGoal>(loaded.GetGoals()[2]);
            Assert.Equal(1, checklist.GetAmountCompleted());
            Assert.Equal(3, checklist.GetTarget());
            Assert.Equal(500, checklist.GetBonus());
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Theory]
    [InlineData("SimpleGoal:missing|fields")]
    [InlineData("UnknownGoal:a|b|1")]
    [InlineData("no type separator")]
    [InlineData("EternalGoal:a|b|notanumber")]
    public void GoalFactory_RejectsBadLines(string line)
    {
        Assert.Throws<FormatException>(() => GoalFactory.FromStringRepresentation(line));
    }

    [Fact]
    public void GoalManager_RecordEvent_RejectsBadIndex()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new GoalManager().RecordEvent(0));
    }
}
