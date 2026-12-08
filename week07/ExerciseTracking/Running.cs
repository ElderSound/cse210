
public class Running : Activity
{
    private double _distance;

    // Constructor
    public Running(string date, int minutes, double distance)
        : base(date, minutes)
    {
        _distance = distance;
    }

    // Return the distance in kilometers
    public override double GetDistance()
    {
        return _distance;
    }

    // Calculate the speed in kilometers per hour
    public override double GetSpeed()
    {
        return (_distance / GetMinutes()) * 60;
    }

    // Calculate the pace in minutes per kilometer
    public override double GetPace()
    {
        return GetMinutes() / _distance;
    }
}
