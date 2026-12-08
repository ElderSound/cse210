
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create a list of activities
        List<Activity> activities = new List<Activity>();

        // Create a running activity
        Running running = new Running("03 Nov 2022", 30, 5.0);

        // Create a cycling activity
        Cycling cycling = new Cycling("03 Nov 2022", 30, 20.0);

        // Create a swimming activity
        Swimming swimming = new Swimming("03 Nov 2022", 30, 20);

        // Add all activities to the same list
        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        // Display the summary of each activity
        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
