
using System;

public abstract class Activity
{
    private string _date;
    private int _minutes;

    // Constructor
    public Activity(string date, int minutes)
    {
        _date = date;
        _minutes = minutes;
    }

    // Return the activity duration
    public int GetMinutes()
    {
        return _minutes;
    }

    // Each activity calculates these values differently
    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();

    // Return the exercise summary
    public string GetSummary()
    {
        return $"{_date} {GetType().Name} ({_minutes} min) - " +
               $"Distance: {GetDistance():F2} km, " +
               $"Speed: {GetSpeed():F2} kph, " +
               $"Pace: {GetPace():F2} min per km";
    }
}
