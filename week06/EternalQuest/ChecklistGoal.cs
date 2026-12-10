using System;

public class ChecklistGoal : Goal
{
    // Private member variables demonstrate encapsulation.
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    // Constructor for creating a new checklist goal.
    public ChecklistGoal(string name, string description,
        int points, int target, int bonus)
        : base(name, description, points)
    {
        _amountCompleted = 0;
        _target = target;
        _bonus = bonus;
    }

    // Constructor for restoring a previously saved goal.
    public ChecklistGoal(string name, string description,
        int points, int target, int bonus, int amountCompleted)
        : base(name, description, points)
    {
        _target = target;
        _bonus = bonus;
        _amountCompleted = amountCompleted;
    }

    // Records an accomplishment and calculates the reward.
    public override int RecordEvent()
    {
        // Prevent duplicate rewards after completion.
        if (IsComplete())
        {
            return 0;
        }

        _amountCompleted++;

        // Award the regular points and completion bonus.
        if (IsComplete())
        {
            return GetPoints() + _bonus;
        }

        return GetPoints();
    }

    // Determines whether the target has been reached.
    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }

    // Displays goal details and checklist progress.
    public override string GetDetailsString()
    {
        return $"{base.GetDetailsString()} -- Completed {_amountCompleted}/{_target} times\n" +
               $"    {GetProgressBar()}";
    }

    // Creativity feature: visual progress bar.
    private string GetProgressBar()
    {
        int barLength = 20;

        double progress = _target > 0
            ? (double)_amountCompleted / _target
            : 0;

        progress = Math.Clamp(progress, 0.0, 1.0);

        int filledLength = (int)(progress * barLength);

        string filled = new string('#', filledLength);
        string empty = new string('-', barLength - filledLength);

        return $"[{filled}{empty}] {progress:P0}";
    }

    // Returns all information required to save the goal.
    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal:{GetShortName()}|{GetDescription()}|{GetPoints()}|{_target}|{_bonus}|{_amountCompleted}";
    }
}
