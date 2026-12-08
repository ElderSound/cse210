
public class Swimming : Activity
{
    private int _laps;

    // Constructor
    public Swimming(string date, int minutes, int laps)
        : base(date, minutes)
    {
        _laps = laps;
    }

    // Calculate the distance in kilometers
    public override double GetDistance()
    {
        return _laps * 50.0 / 1000;
    }

    // Calculate the speed in kilometers per hour
    public override double GetSpeed()
    {
        return (GetDistance() / GetMinutes()) * 60;
    }

    // Calculate the pace in minutes per kilometer
    public override double GetPace()
    {
        return GetMinutes() / GetDistance();
    }
}
