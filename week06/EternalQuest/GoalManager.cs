using System;
using System.Collections.Generic;
using System.IO;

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
        string choice = "";

        while (choice != "6")
        {
            DisplayPlayerInfo();
            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoalDetails();
                    break;
                case "3":
                    SaveGoals();
                    break;
                case "4":
                    LoadGoals();
                    break;
                case "5":
                    RecordEvent();
                    break;
                case "6":
                    Console.WriteLine("Keep striving on your Eternal Quest! Goodbye.");
                    break;
                default:
                    Console.WriteLine("Invalid option. Please enter a number from 1 to 6.");
                    break;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        int level = GetLevel(_score);
        string title = GetLevelTitle(level);
        int pointsToNext = (level * 500) - Math.Max(0, _score);

        Console.WriteLine($"\nYou have {_score} points. | Level {level}: {title} ({pointsToNext} pts to next level)");
    }

    private int GetLevel(int score)
    {
        if (score < 0)
        {
            return 1;
        }
        return (score / 500) + 1;
    }

    private string GetLevelTitle(int level)
    {
        if (level == 1) return "Novice Seeker";
        if (level == 2) return "Apprentice Disciple";
        if (level == 3) return "Faithful Warrior";
        if (level == 4) return "Master Pioneer";
        return "Eternal Champion";
    }

    public void ListGoalNames()
    {
        Console.WriteLine("\nThe goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetName()}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("\nNo goals have been created or loaded yet.");
            return;
        }

        Console.WriteLine("\nThe goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("\nThe types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (Bad Habit Penalty)");
        Console.Write("Which type of goal would you like to create? ");
        string typeChoice = Console.ReadLine();

        if (typeChoice != "1" && typeChoice != "2" && typeChoice != "3" && typeChoice != "4")
        {
            Console.WriteLine("Invalid goal type selected.");
            return;
        }

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();

        int points = ReadValidInt(typeChoice == "4"
            ? "How many points should be deducted when this habit occurs? "
            : "What is the amount of points associated with this goal? ");

        if (typeChoice == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (typeChoice == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else if (typeChoice == "3")
        {
            int target = ReadValidInt("How many times does this goal need to be accomplished for a bonus? ");
            int bonus = ReadValidInt("What is the bonus for accomplishing it that many times? ");
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
        else if (typeChoice == "4")
        {
            _goals.Add(new NegativeGoal(name, description, points));
        }

        Console.WriteLine("Goal created successfully!");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("\nThere are no goals available to record.");
            return;
        }

        ListGoalNames();
        int goalNumber = ReadValidInt("Which goal did you accomplish? ");

        if (goalNumber < 1 || goalNumber > _goals.Count)
        {
            Console.WriteLine("Invalid goal selection.");
            return;
        }

        int previousLevel = GetLevel(_score);
        Goal selectedGoal = _goals[goalNumber - 1];
        int pointsEarned = selectedGoal.RecordEvent();
        _score += pointsEarned;

        if (pointsEarned > 0)
        {
            Console.WriteLine($"Congratulations! You have earned {pointsEarned} points!");
            Console.WriteLine($"You now have {_score} points.");

            int newLevel = GetLevel(_score);
            if (newLevel > previousLevel)
            {
                Console.WriteLine($"*** LEVEL UP! You are now Level {newLevel}: {GetLevelTitle(newLevel)}! ***");
            }
        }
        else if (pointsEarned < 0)
        {
            Console.WriteLine($"Oh no! You lost {Math.Abs(pointsEarned)} points due to a bad habit.");
            Console.WriteLine($"You now have {_score} points.");
        }
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("Invalid filename.");
            return;
        }

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine($"Goals and score saved to {filename}.");
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        if (lines.Length == 0)
        {
            Console.WriteLine("The file is empty.");
            return;
        }

        _goals.Clear();
        _score = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrWhiteSpace(line)) continue;

            int colonIndex = line.IndexOf(':');
            if (colonIndex == -1) continue;

            string goalType = line.Substring(0, colonIndex);
            string details = line.Substring(colonIndex + 1);
            string[] parts = details.Split('|');

            if (goalType == "SimpleGoal" && parts.Length >= 4)
            {
                string name = parts[0];
                string description = parts[1];
                int points = int.Parse(parts[2]);
                bool isComplete = bool.Parse(parts[3]);
                _goals.Add(new SimpleGoal(name, description, points, isComplete));
            }
            else if (goalType == "EternalGoal" && parts.Length >= 3)
            {
                string name = parts[0];
                string description = parts[1];
                int points = int.Parse(parts[2]);
                _goals.Add(new EternalGoal(name, description, points));
            }
            else if (goalType == "ChecklistGoal" && parts.Length >= 6)
            {
                string name = parts[0];
                string description = parts[1];
                int points = int.Parse(parts[2]);
                int bonus = int.Parse(parts[3]);
                int target = int.Parse(parts[4]);
                int amountCompleted = int.Parse(parts[5]);
                _goals.Add(new ChecklistGoal(name, description, points, bonus, target, amountCompleted));
            }
            else if (goalType == "NegativeGoal" && parts.Length >= 4)
            {
                string name = parts[0];
                string description = parts[1];
                int points = int.Parse(parts[2]);
                int timesTriggered = int.Parse(parts[3]);
                _goals.Add(new NegativeGoal(name, description, points, timesTriggered));
            }
        }

        Console.WriteLine($"Goals and score loaded successfully from {filename}.");
    }

    private int ReadValidInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (int.TryParse(input, out int result) && result >= 0)
            {
                return result;
            }
            Console.WriteLine("Please enter a valid non-negative integer.");
        }
    }
}