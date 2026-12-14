namespace Cse210.Week07.ExerciseTracking;

internal static class Program
{
    private static void Main()
    {
        List<Activity> activities = new List<Activity>();

        Running running =
            new Running(new DateTime(2022, 11, 3), 30, 3.0);

        Cycling cycling =
            new Cycling(new DateTime(2022, 11, 4), 45, 12.0);

        Swimming swimming =
            new Swimming(new DateTime(2022, 11, 5), 30, 20);

        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
