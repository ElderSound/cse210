
public abstract class Goal
{
    protected string _shortName;
    protected string _description;
    protected int _points;

    // Constructor
    public Goal(string name, string description, int points)
    {
        _shortName = name;
        _description = description;
        _points = points;
    }

    // I chose int instead of void because recording a goal
    // needs to return the points earned, including bonuses.
    public abstract int RecordEvent();

    // Check if the goal is completed
    public abstract bool IsComplete();

    // Return the goal details
    public virtual string GetDetailsString()
    {
        string checkBox = "[ ]";

        if (IsComplete())
        {
            checkBox = "[X]";
        }

        return $"{checkBox} {_shortName} ({_description})";
    }

    // Return the goal information for saving
    public abstract string GetStringRepresentation();
}
