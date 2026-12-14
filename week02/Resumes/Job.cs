namespace Cse210.Week02.Resumes;

public class Job
{
    public string _company = "";
    public string _jobTitle = "";
    public int _startYear = 0;
    public int _endYear = 0;

    public string GetDisplayText() => $"{_jobTitle} ({_company}) {_startYear}-{_endYear}";

    public void Display()
    {
        Console.WriteLine(GetDisplayText());
    }
}
