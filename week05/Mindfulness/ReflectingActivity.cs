using Cse210.Common;

namespace Cse210.Week05.Mindfulness;

public class ReflectingActivity : Activity
{
    private readonly PromptBag _prompts;
    private readonly PromptBag _questions;

    public ReflectingActivity()
        : base(
            "Reflecting Activity",
            "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life."
        )
    {
        _prompts = new PromptBag(new List<string>
        {
            "Think of a time when you stood up for someone else.",
            "Think of a time when you did something really difficult.",
            "Think of a time when you helped someone in need.",
            "Think of a time when you did something truly selfless.",
        });

        _questions = new PromptBag(new List<string>
        {
            "Why was this experience meaningful to you?",
            "Have you ever done anything like this before?",
            "How did you get started?",
            "How did you feel when it was complete?",
            "What made this time different than other times when you were not as successful?",
            "What is your favorite thing about this experience?",
            "What could you learn from this experience that applies to other situations?",
            "What did you learn about yourself through this experience?",
            "How can you keep this experience in mind in the future?",
        });
    }

    public string GetRandomPrompt()
    {
        return _prompts.Next();
    }

    public string GetRandomQuestion()
    {
        return _questions.Next();
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine();
        Console.WriteLine("Consider the following prompt: ");
        Console.WriteLine();

        Console.WriteLine($"--- {GetRandomPrompt()}");

        Console.WriteLine();
        Console.WriteLine("When you have something in mind, press enter to continue.");

        ConsoleInput.ReadLine();

        Console.WriteLine("Now ponder on each of the following questions as they relate to this experience.");

        Console.WriteLine();

        Console.Write("You may begin in: ");
        ShowCountDown(5);

        Console.WriteLine();
        Console.WriteLine();

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        while (DateTime.Now < endTime)
        {
            Console.Write($"> {GetRandomQuestion()} ");

            ShowSpinner(5);

            Console.WriteLine();
        }

        DisplayEndingMessage();
    }
}
