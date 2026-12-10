using System;

public class EternalGoal : Goal
{
    // Constructor initializes the inherited attributes.
    public EternalGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    // Awards points every time the goal is accomplished.
    public override int RecordEvent()
    {
        return GetPoints();
    }

    // Eternal goals are never permanently completed.
    public override bool IsComplete()
    {
        return false;
    }

    // Returns the information required to save the goal.
    public override string GetStringRepresentation()
    {
        return $"EternalGoal:{GetShortName()}|{GetDescription()}|{GetPoints()}";
    }
}
