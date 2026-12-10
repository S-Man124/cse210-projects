using System;

public abstract class Goal
{
    // Private member variables demonstrate encapsulation.
    private string _shortName;
    private string _description;
    private int _points;

    // Constructor initializes the common goal attributes.
    public Goal(string name, string description, int points)
    {
        _shortName = name;
        _description = description;
        _points = points;
    }

    // Returns the name of the goal.
    public string GetShortName()
    {
        return _shortName;
    }

    // Provides controlled access to the description.
    protected string GetDescription()
    {
        return _description;
    }

    // Provides controlled access to the point value.
    protected int GetPoints()
    {
        return _points;
    }

    // Each derived class implements its own reward logic.
    public abstract int RecordEvent();

    // Each derived class determines its completion status.
    public abstract bool IsComplete();

    // Provides a standard goal display format.
    public virtual string GetDetailsString()
    {
        string checkbox = IsComplete() ? "[X]" : "[ ]";

        return $"{checkbox} {_shortName} ({_description})";
    }

    // Each derived class provides its own save format.
    public abstract string GetStringRepresentation();
}
