using System;

public class NegativeGoal : Goal
{
    private int _timesTriggered;

    public NegativeGoal(string name, string description, int points) : base(name, description, Math.Abs(points))
    {
        _timesTriggered = 0;
    }

    public NegativeGoal(string name, string description, int points, int timesTriggered) : base(name, description, Math.Abs(points))
    {
        _timesTriggered = timesTriggered;
    }

    public override int RecordEvent()
    {
        _timesTriggered++;
        return -_points;
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[!] {_shortName} ({_description}) -- Penalty: -{_points} pts (Triggered: {_timesTriggered} times)";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{_shortName}|{_description}|{_points}|{_timesTriggered}";
    }
}