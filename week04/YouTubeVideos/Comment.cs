namespace Cse210.Week04.YouTubeVideos;

public class Comment
{
    public string _name;
    public string _text;

    public Comment(string name, string text)
    {
        _name = name;
        _text = text;
    }

    public string GetDisplayText() => $"{_name}: {_text}";

    public void Display()
    {
        Console.WriteLine(GetDisplayText());
    }
}
