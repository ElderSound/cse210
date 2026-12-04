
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

    // Record the completion of a goal
    public abstract void RecordEvent();

    // Check if the goal is complete
    public abstract bool IsComplete();

    // Return the goal details
    public virtual string GetDetailsString()
    {
        return "";
    }

    // Return the goal information for saving
    public abstract string GetStringRepresentation();
}
