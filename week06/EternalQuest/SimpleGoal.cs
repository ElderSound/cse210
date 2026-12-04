
public class SimpleGoal : Goal
{
    private bool _isComplete;

    // Constructor
    public SimpleGoal(string name, string description, int points)
        : base(name, description, points)
    {
        _isComplete = false;
    }

    // Record when the goal is completed
    public override void RecordEvent()
    {
    }

    // Check if the goal is complete
    public override bool IsComplete()
    {
        return _isComplete;
    }

    // Return the goal information for saving
    public override string GetStringRepresentation()
    {
        return "";
    }
}
