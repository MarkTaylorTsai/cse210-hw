using Cse210.Common;

namespace Cse210.Week05.Mindfulness;

internal static class Program
{
    private static void Main()
    {
        string choice = "";

        while (choice != "4")
        {
            ConsoleInput.Clear();

            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");

            choice = ConsoleInput.ReadLine("Select a choice from the menu: ").Trim();

            if (choice == "1")
            {
                BreathingActivity breathing =
                    new BreathingActivity();

                breathing.Run();
            }
            else if (choice == "2")
            {
                ReflectingActivity reflecting =
                    new ReflectingActivity();

                reflecting.Run();
            }
            else if (choice == "3")
            {
                ListingActivity listing =
                    new ListingActivity();

                listing.Run();
            }
            else if (choice == "4")
            {
                Console.WriteLine("Goodbye!");
            }
            else
            {
                Console.WriteLine("Please enter a valid option.");

                Thread.Sleep(1500);
            }
        }
    }
}
