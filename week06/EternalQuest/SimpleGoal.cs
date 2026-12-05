
public class SimpleGoal : Goal
{
    private bool _isComplete;

    // Constructor
    public SimpleGoal(string name, string description, int points)
        : base(name, description, points)
    {
        _isComplete = false;
    }

    // Record the goal and return the points earned
    public override int RecordEvent()
    {
        if (!_isComplete)
        {
            _isComplete = true;
            return _points;
        }

        return 0;
    }

    // Check if the goal is complete
    public override bool IsComplete()
    {
        return _isComplete;
    }

    // Return the goal information for saving
    public override string GetStringRepresentation()
    {
        return $"SimpleGoal:{_shortName},{_description},{_points},{_isComplete}";
    }

    // Restore the completion status when loading a file
    public void SetComplete(bool isComplete)
    {
        _isComplete = isComplete;
    }
}
