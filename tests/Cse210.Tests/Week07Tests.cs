using Cse210.Week07.ExerciseTracking;

namespace Cse210.Tests;

public class Week07Tests
{
    private static readonly DateTime Date = new DateTime(2022, 11, 3);

    [Fact]
    public void Running_ComputesSpeedAndPaceFromDistance()
    {
        var running = new Running(Date, 30, 3.0);

        Assert.Equal(3.0, running.GetDistance());
        Assert.Equal(6.0, running.GetSpeed(), 6);
        Assert.Equal(10.0, running.GetPace(), 6);
        Assert.Equal("03 Nov 2022 Running (30 min) - Distance 3.0 miles, Speed 6.0 mph, Pace: 10.0 min per mile", running.GetSummary());
    }

    [Fact]
    public void Cycling_ComputesDistanceAndPaceFromSpeed()
    {
        var cycling = new Cycling(Date, 45, 12.0);

        Assert.Equal(9.0, cycling.GetDistance(), 6);
        Assert.Equal(5.0, cycling.GetPace(), 6);
    }

    [Fact]
    public void Swimming_ConvertsLapsToMiles()
    {
        var swimming = new Swimming(Date, 30, 20);

        Assert.Equal(0.62, swimming.GetDistance(), 6);
        Assert.Equal(1.24, swimming.GetSpeed(), 6);
    }

    [Fact]
    public void Activities_RejectZeroValues()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Running(Date, 0, 3));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Cycling(Date, 30, 0));
    }
}
