using System;

/*
 * Exceeding Requirements / Creativity:
 * 1. Leveling and Rank System: The player levels up every 500 points, earning
 *    progressive titles (Novice Seeker, Apprentice Disciple, Faithful Warrior,
 *    Master Pioneer, Eternal Champion) and receiving a celebration message upon
 *    leveling up, along with progress tracking toward the next level.
 * 2. NegativeGoal Class (Polymorphic Habit Tracker): Added a fourth derived class
 *    from Goal that tracks bad habits. Recording a NegativeGoal deducts points from
 *    the user's score and tracks how many times the habit occurred, saved and loaded
 *    alongside standard goals.
 * 3. Duplicate Completion Protection & Input Validation: Prevents awarding duplicate
 *    points if an already-completed SimpleGoal or ChecklistGoal is recorded again,
 *    and validates all numeric and file inputs safely.
 */

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}