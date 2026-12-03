
using System;

class Program
{
    static void Main(string[] args)
    {
        string option = "";
        int completedActivities = 0;

        // Creativity: I added a counter to track how many
        // mindfulness activities the user completes.
        // The total is displayed when the user quits.

        while (option != "4")
        {
            Console.Clear();

            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");

            option = Console.ReadLine() ?? "";

            if (option == "1")
            {
                BreathingActivity breathing = new BreathingActivity();
                breathing.Run();
                completedActivities++;
            }
            else if (option == "2")
            {
                ReflectingActivity reflecting = new ReflectingActivity();
                reflecting.Run();
                completedActivities++;
            }
            else if (option == "3")
            {
                ListingActivity listing = new ListingActivity();
                listing.Run();
                completedActivities++;
            }
            else if (option == "4")
            {
                Console.WriteLine();
                Console.WriteLine("Thank you for using the Mindfulness Program!");
                Console.WriteLine($"You completed {completedActivities} activities.");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Invalid option. Please try again.");
            }

            if (option != "4")
            {
                Console.WriteLine();
                Console.WriteLine("Press Enter to return to the menu.");
                Console.ReadLine();
            }
        }
    }
}
