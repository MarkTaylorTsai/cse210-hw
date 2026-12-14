using Cse210.Common;

namespace Cse210.Week02.Journal;

internal static class Program
{
    private static void Main()
    {
        Journal journal = new Journal();
        PromptGenerator promptGenerator = new PromptGenerator();
        promptGenerator._prompts.Add("What was the best part of your day?");
        promptGenerator._prompts.Add("What was the worst part of your day?");
        promptGenerator._prompts.Add("What did you learn today?");
        promptGenerator._prompts.Add("What are you grateful for today?");
        promptGenerator._prompts.Add("What is something you want to improve on?");

        Console.WriteLine("Welcome to the Journal Program!");

        while (true)
        {
            Console.WriteLine("Please select one of the following choices:");
            Console.WriteLine("1. Write");
            Console.WriteLine("2. Display");
            Console.WriteLine("3. Load");
            Console.WriteLine("4. Save");
            Console.WriteLine("5. Quit");
            string choice = ConsoleInput.ReadLine("What would you like to do? ").Trim();

            if (choice == "1")
            {
                Entry entry = new Entry();
                entry._date = DateTime.Now.ToShortDateString();
                entry._promptText = promptGenerator.GetRandomPrompt();
                Console.WriteLine(entry._promptText);
                entry._entryText = ConsoleInput.ReadLine("> ");
                journal.AddEntry(entry);
            }
            else if (choice == "2")
            {
                journal.DisplayAll();
            }
            else if (choice == "3")
            {
                string filename = ConsoleInput.ReadLine("What is the filename? ").Trim();
                Console.WriteLine(journal.LoadFromFile(filename)
                    ? $"Loaded {journal._entries.Count} entries."
                    : $"Could not find the file \"{filename}\".");
            }
            else if (choice == "4")
            {
                string filename = ConsoleInput.ReadLine("What is the filename? ").Trim();
                try
                {
                    journal.SaveToFile(filename);
                    Console.WriteLine($"Saved {journal._entries.Count} entries.");
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
                {
                    Console.WriteLine($"Could not save the journal: {ex.Message}");
                }
            }
            else if (choice == "5")
            {
                break;
            }
            else
            {
                Console.WriteLine("Please choose a number from 1 to 5.");
            }
        }
    }
}
