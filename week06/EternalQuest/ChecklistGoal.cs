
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

    // Record progress and return the points earned
    public override int RecordEvent()
    {
        if (IsComplete())
        {
            return 0;
        }

        _amountCompleted++;

        if (IsComplete())
        {
            return _points + _bonus;
        }

        return _points;
    }

    // Check if the goal is complete
    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }

    // Return the goal details with progress
    public override string GetDetailsString()
    {
        string details = base.GetDetailsString();

        return $"{details} -- Currently completed: {_amountCompleted}/{_target}";
    }

    // Return the goal information for saving
    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal:{_shortName},{_description},{_points},{_target},{_bonus},{_amountCompleted}";
    }

    // Restore progress when loading saved goals
    public void SetAmountCompleted(int amountCompleted)
    {
        _amountCompleted = amountCompleted;
    }
}
