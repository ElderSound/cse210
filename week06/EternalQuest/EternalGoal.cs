
public class EternalGoal : Goal
{
    // Constructor
    public EternalGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    // Record the goal and return points every time
    public override int RecordEvent()
    {
        return _points;
    }

    // Eternal goals are never completed
    public override bool IsComplete()
    {
        return false;
    }

    // Return the goal information for saving
    public override string GetStringRepresentation()
    {
        return $"EternalGoal:{_shortName},{_description},{_points}";
    }
}
