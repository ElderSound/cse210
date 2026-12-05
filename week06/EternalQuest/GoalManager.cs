
using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    // Constructor
    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    // Start the program menu
    public void Start()
    {
        int choice = 0;

        while (choice != 6)
        {
            Console.WriteLine();
            DisplayPlayerInfo();

            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                choice = 0;
            }

            Console.WriteLine();

            if (choice == 1)
            {
                CreateGoal();
            }
            else if (choice == 2)
            {
                ListGoalDetails();
            }
            else if (choice == 3)
            {
                SaveGoals();
            }
            else if (choice == 4)
            {
                LoadGoals();
            }
            else if (choice == 5)
            {
                RecordEvent();
            }
            else if (choice == 6)
            {
                Console.WriteLine("Thank you for using Eternal Quest!");
            }
            else
            {
                Console.WriteLine("Invalid option. Please try again.");
            }
        }
    }

    // Display the player's score and level
    public void DisplayPlayerInfo()
    {
        // Extra feature: a new level is reached every 500 points
        int level = (_score / 500) + 1;

        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine($"Current Level: {level}");
    }

    // Display goal names for selecting a goal
    public void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            string details = _goals[i].GetDetailsString();

            Console.WriteLine($"{i + 1}. {details}");
        }
    }

    // Display all goals and their progress
    public void ListGoalDetails()
    {
        Console.WriteLine("The goals are:");

        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals have been created yet.");
            return;
        }

        ListGoalNames();
    }

    // Create a new goal
    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");

        if (!int.TryParse(Console.ReadLine(), out int type) ||
            type < 1 || type > 3)
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine() ?? "";

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine() ?? "";

        int points = ReadNumber("What is the amount of points associated with this goal? ");

        if (points <= 0)
        {
            Console.WriteLine("Points must be greater than zero.");
            return;
        }

        if (type == 1)
        {
            SimpleGoal goal = new SimpleGoal(name, description, points);
            _goals.Add(goal);
        }
        else if (type == 2)
        {
            EternalGoal goal = new EternalGoal(name, description, points);
            _goals.Add(goal);
        }
        else if (type == 3)
        {
            int target = ReadNumber("How many times does this goal need to be accomplished? ");
            int bonus = ReadNumber("What is the bonus for accomplishing it that many times? ");

            if (target <= 0 || bonus < 0)
            {
                Console.WriteLine("Invalid target or bonus.");
                return;
            }

            ChecklistGoal goal = new ChecklistGoal(
                name, description, points, target, bonus
            );

            _goals.Add(goal);
        }

        Console.WriteLine("Goal created successfully!");
    }

    // Record an event and update the score
    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("There are no goals to record.");
            return;
        }

        Console.WriteLine("The goals are:");
        ListGoalNames();

        int number = ReadNumber("Which goal did you accomplish? ");

        if (number < 1 || number > _goals.Count)
        {
            Console.WriteLine("Invalid goal number.");
            return;
        }

        Goal goal = _goals[number - 1];

        int pointsEarned = goal.RecordEvent();

        _score += pointsEarned;

        if (pointsEarned > 0)
        {
            Console.WriteLine($"Congratulations! You have earned {pointsEarned} points!");
            Console.WriteLine($"You now have {_score} points.");
        }
        else
        {
            Console.WriteLine("This goal has already been completed.");
        }
    }

    // Save goals and score to a file
    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("Invalid filename.");
            return;
        }

        try
        {
            using (StreamWriter outputFile = new StreamWriter(filename))
            {
                outputFile.WriteLine(_score);

                foreach (Goal goal in _goals)
                {
                    outputFile.WriteLine(goal.GetStringRepresentation());
                }
            }

            Console.WriteLine("Goals saved successfully!");
        }
        catch (IOException)
        {
            Console.WriteLine("Error saving the file.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("You do not have permission to save this file.");
        }
    }

    // Load goals and score from a file
    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine() ?? "";

        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(filename);

            if (lines.Length == 0)
            {
                Console.WriteLine("The file is empty.");
                return;
            }

            int loadedScore = int.Parse(lines[0]);
            List<Goal> loadedGoals = new List<Goal>();

            for (int i = 1; i < lines.Length; i++)
            {
                string[] goalData = lines[i].Split(':', 2);

                if (goalData.Length != 2)
                {
                    throw new FormatException();
                }

                string goalType = goalData[0];
                string[] details = goalData[1].Split(',');

                string name = details[0];
                string description = details[1];
                int points = int.Parse(details[2]);

                if (goalType == "SimpleGoal")
                {
                    SimpleGoal goal = new SimpleGoal(name, description, points);

                    bool isComplete = bool.Parse(details[3]);
                    goal.SetComplete(isComplete);

                    loadedGoals.Add(goal);
                }
                else if (goalType == "EternalGoal")
                {
                    EternalGoal goal = new EternalGoal(name, description, points);
                    loadedGoals.Add(goal);
                }
                else if (goalType == "ChecklistGoal")
                {
                    int target = int.Parse(details[3]);
                    int bonus = int.Parse(details[4]);
                    int amountCompleted = int.Parse(details[5]);

                    ChecklistGoal goal = new ChecklistGoal(
                        name, description, points, target, bonus
                    );

                    goal.SetAmountCompleted(amountCompleted);
                    loadedGoals.Add(goal);
                }
                else
                {
                    throw new FormatException();
                }
            }

            _goals = loadedGoals;
            _score = loadedScore;

            Console.WriteLine("Goals loaded successfully!");
        }
        catch (FormatException)
        {
            Console.WriteLine("The file contains invalid goal data.");
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("The file contains incomplete goal data.");
        }
        catch (IOException)
        {
            Console.WriteLine("Error reading the file.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("You do not have permission to read this file.");
        }
    }

    // Read a whole number from the user
    private int ReadNumber(string message)
    {
        Console.Write(message);

        if (int.TryParse(Console.ReadLine(), out int number))
        {
            return number;
        }

        return -1;
    }
}
