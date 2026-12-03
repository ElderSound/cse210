
using System;

public class BreathingActivity : Activity
{
    // Constructor
    public BreathingActivity() : base()
    {
        _name = "Breathing Activity";
        _description = "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.";
        _duration = 0;
    }

    // Run the breathing activity
    public void Run()
    {
        DisplayStartingMessage();

        DateTime endTime = DateTime.Now.AddSeconds(_duration);

        while (DateTime.Now < endTime)
        {
            // Breathe in
            Console.Write("Breathe in... ");
            ShowCountDown(4);
            Console.WriteLine();

            // Check if the activity time is over
            if (DateTime.Now >= endTime)
            {
                break;
            }

            // Breathe out
            Console.Write("Breathe out... ");
            ShowCountDown(4);
            Console.WriteLine();
            Console.WriteLine();
        }

        DisplayEndingMessage();
    }
}
