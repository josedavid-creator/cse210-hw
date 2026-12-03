using System;
using System.Collections.Generic;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        // TODO: Implement main menu loop
    }

    public void DisplayPlayerInfo()
    {
        // TODO: Display score
    }

    public void ListGoalNames()
    {
        // TODO: List goal names
    }

    public void ListGoalDetails()
    {
        // TODO: List goal details
    }

    public void CreateGoal()
    {
        // TODO: Create a new goal
    }

    public void RecordEvent()
    {
        // TODO: Record an event for a goal
    }

    public void SaveGoals()
    {
        // TODO: Save goals to file
    }

    public void LoadGoals()
    {
        // TODO: Load goals from file
    }
}