namespace Cse210.Week02.Journal;

public class PromptGenerator
{
    public List<string> _prompts = new List<string>();

    public string GetRandomPrompt()
    {
        if (_prompts.Count == 0)
        {
            throw new InvalidOperationException("Add at least one prompt first.");
        }

        return _prompts[Random.Shared.Next(_prompts.Count)];
    }
}
