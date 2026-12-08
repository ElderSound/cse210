
public class Cycling : Activity
{
    private double _speed;

    // Constructor
    public Cycling(string date, int minutes, double speed)
        : base(date, minutes)
    {
        _speed = speed;
    }

    // Calculate the distance in kilometers
    public override double GetDistance()
    {
        return (_speed / 60) * GetMinutes();
    }

    // Return the speed in kilometers per hour
    public override double GetSpeed()
    {
        return _speed;
    }

    // Calculate the pace in minutes per kilometer
    public override double GetPace()
    {
        return 60 / _speed;
    }
}
