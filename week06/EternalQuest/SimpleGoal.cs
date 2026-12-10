using System;

public class SimpleGoal : Goal
{
    // Tracks whether the goal has been completed.
    private bool _isComplete;

    // Constructor for creating a new simple goal.
    public SimpleGoal(string name, string description, int points)
        : base(name, description, points)
    {
        _isComplete = false;
    }

    // Constructor for restoring a previously saved goal.
    public SimpleGoal(string name, string description, int points,
        bool isComplete)
        : base(name, description, points)
    {
        _isComplete = isComplete;
    }

    // Records the accomplishment and awards points.
    public override int RecordEvent()
    {
        if (_isComplete)
        {
            return 0;
        }

        _isComplete = true;

        return GetPoints();
    }

    // Returns the current completion status.
    public override bool IsComplete()
    {
        return _isComplete;
    }

    // Returns the information required to save the goal.
    public override string GetStringRepresentation()
    {
        return $"SimpleGoal:{GetShortName()}|{GetDescription()}|{GetPoints()}|{_isComplete}";
    }
}
