
using System;

class Program
{
    static void Main(string[] args)
    {
        // Creativity: I added a leveling system to the Eternal Quest
        // program. The player starts at level 1 and gains a new level
        // every 500 points earned. The current level is displayed
        // in the main menu by the GoalManager class.

        GoalManager goalManager = new GoalManager();

        goalManager.Start();
    }
}
