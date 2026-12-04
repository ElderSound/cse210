
public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    // Constructor
    public ChecklistGoal(
        string name,
        string description,
        int points,
        int target,
        int bonus
    ) : base(name, description, points)
    {
        _amountCompleted = 0;
        _target = target;
        _bonus = bonus;
    }

    // Record the goal event
    public override void RecordEvent()
    {
    }

    // Check if the goal is complete
    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }

    // Return the goal details
    public override string GetDetailsString()
    {
        return "";
    }

    // Return the goal information for saving
    public override string GetStringRepresentation()
    {
        return "";
    }
}
