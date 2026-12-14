using System.Globalization;

namespace Cse210.Week07.ExerciseTracking;

public abstract class Activity
{
    private DateTime _date;
    private int _minutes;

    protected Activity(DateTime date, int minutes)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(minutes);
        _date = date;
        _minutes = minutes;
    }

    public int GetMinutes()
    {
        return _minutes;
    }

    /// <summary>Distance in miles.</summary>
    public abstract double GetDistance();

    /// <summary>Speed in miles per hour.</summary>
    public abstract double GetSpeed();

    /// <summary>Pace in minutes per mile.</summary>
    public abstract double GetPace();

    public virtual string GetSummary()
    {
        string dateTime = _date.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);

        return $"{dateTime} {GetType().Name} ({_minutes} min) - " +
                $"Distance {GetDistance():0.0} miles, " +
                $"Speed {GetSpeed():0.0} mph, " +
                $"Pace: {GetPace():0.0} min per mile";
    }
}
