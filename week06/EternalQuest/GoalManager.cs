using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    // Private member variables demonstrate encapsulation.
    private List<Goal> _goals;
    private int _score;
    private readonly AchievementManager _achievementManager;

    // Constructor initializes the goal collection and score.
    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
        _achievementManager = new AchievementManager();
    }

    // Controls the main application loop.
    public void Start()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("     ETERNAL QUEST: PATH TO EXCELLENCE");
            Console.WriteLine("========================================");

            DisplayPlayerInfo();

            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.WriteLine("  7. View Achievements");
            Console.WriteLine("  8. View Player Dashboard");

            int choice = ReadInteger(
                "Select a choice from the menu: ", 1, 8);

            switch (choice)
            {
                case 1:
                    CreateGoal();
                    break;

                case 2:
                    ListGoalDetails();
                    break;

                case 3:
                    SaveGoals();
                    break;

                case 4:
                    LoadGoals();
                    break;

                case 5:
                    RecordEvent();
                    break;

                case 8:
                    DisplayDashboard();
                    break;

                case 7:
                    _achievementManager.DisplayAchievements(_score);
                    break;

                case 6:
                    running = false;
                    Console.WriteLine("\nThank you for playing Eternal Quest!");
                    Console.WriteLine("Keep progressing towards excellence.");
                    break;
            }
        }
    }

    // Displays the player's current score.
    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"\nYou have {_score:N0} points.");
        _achievementManager.DisplayLevelProgress(_score);

        Console.WriteLine(
            $"Achievements: {_achievementManager.GetAchievementCount(_score)}/6");
    }

    // Displays the names of all available goals.
    public void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {_goals[i].GetShortName()}");
        }
    }

    // Demonstrates polymorphism through goal details.
    public void ListGoalDetails()
    {
        Console.WriteLine("\nYour Goals:");

        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals have been created yet.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    // Creates a new goal of the selected type.
    public void CreateGoal()
    {
        Console.WriteLine("\nThe types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");

        int type = ReadInteger(
            "Which type of goal would you like to create? ", 1, 3);

        string name = ReadText("What is the name of your goal? ");

        string description = ReadText(
            "What is a short description of it? ");

        int points = ReadInteger(
            "How many points are associated with this goal? ",
            1, 1000000);

        Goal newGoal;

        switch (type)
        {
            case 1:
                newGoal = new SimpleGoal(
                    name, description, points);
                break;

            case 2:
                newGoal = new EternalGoal(
                    name, description, points);
                break;

            case 3:
                int target = ReadInteger(
                    "How many times must this goal be accomplished? ",
                    1, 1000000);

                int bonus = ReadInteger(
                    "What is the completion bonus? ",
                    0, 1000000);

                newGoal = new ChecklistGoal(
                    name, description, points, target, bonus);
                break;

            default:
                return;
        }

        _goals.Add(newGoal);

        Console.WriteLine("\nGoal created successfully!");
    }

    // Records an accomplishment using runtime polymorphism.
    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("\nNo goals are available.");
            Console.WriteLine("Create a goal first.");
            return;
        }

        Console.WriteLine("\nThe goals are:");

        ListGoalNames();

        int choice = ReadInteger(
            "Which goal did you accomplish? ",
            1, _goals.Count);

        Goal selectedGoal = _goals[choice - 1];

        if (selectedGoal.IsComplete())
        {
            Console.WriteLine("\nThis goal is already completed.");
            Console.WriteLine("No additional points awarded.");
            return;
        }

        // Prevent integer overflow before recording an event.
        if (_score > int.MaxValue - 2000000)
        {
            Console.WriteLine("\nThe score limit has been reached.");
            return;
        }

        // Runtime polymorphism selects the correct reward logic.
        int previousScore = _score;

        int pointsEarned = selectedGoal.RecordEvent();

        _score += pointsEarned;

        Console.WriteLine(
            $"\nCongratulations! You earned {pointsEarned:N0} points!");

        if (selectedGoal.IsComplete())
        {
            Console.WriteLine("Excellent work! Goal completed!");
        }

        Console.WriteLine(
            $"You now have {_score:N0} points.");

        _achievementManager.CheckMilestones(
            previousScore, _score);
    }

    // Saves goals safely using a temporary file.
    public void SaveGoals()
    {
        string filename = ReadText(
            "What is the filename for the goal file? ");

        string temporaryFile = "";

        try
        {
            string fullPath = Path.GetFullPath(filename);

            temporaryFile = fullPath
                + "." + Guid.NewGuid().ToString("N") + ".tmp";

            using (StreamWriter writer =
                new StreamWriter(temporaryFile))
            {
                writer.WriteLine(_score);

                foreach (Goal goal in _goals)
                {
                    writer.WriteLine(
                        goal.GetStringRepresentation());
                }
            }

            // Replace the destination only after writing succeeds.
            File.Move(temporaryFile, fullPath, true);

            Console.WriteLine("\nGoals saved successfully!");
            Console.WriteLine($"File: {filename}");
            Console.WriteLine($"Goals saved: {_goals.Count}");
            Console.WriteLine($"Score saved: {_score:N0}");
        }
        catch (Exception ex) when (
            ex is IOException ||
            ex is UnauthorizedAccessException ||
            ex is ArgumentException ||
            ex is NotSupportedException)
        {
            Console.WriteLine(
                $"\nUnable to save goals: {ex.Message}");
        }
        finally
        {
            // Remove incomplete temporary files.
            if (!string.IsNullOrEmpty(temporaryFile))
            {
                try
                {
                    if (File.Exists(temporaryFile))
                    {
                        File.Delete(temporaryFile);
                    }
                }
                catch (IOException)
                {
                    Console.WriteLine(
                        "Warning: Temporary file cleanup failed.");
                }
                catch (UnauthorizedAccessException)
                {
                    Console.WriteLine(
                        "Warning: Temporary file cleanup denied.");
                }
            }
        }
    }

    // Loads the player's score and reconstructs all goals.
    public void LoadGoals()
    {
        string filename = ReadText(
            "What is the filename for the goal file? ");

        try
        {
            if (!File.Exists(filename))
            {
                Console.WriteLine("\nThe specified file does not exist.");
                return;
            }

            string[] lines = File.ReadAllLines(filename);

            if (lines.Length == 0)
            {
                throw new FormatException("The save file is empty.");
            }

            int loadedScore = ParseNumber(
                lines[0], 0, int.MaxValue);

            // Use temporary storage to protect existing data.
            List<Goal> loadedGoals = new List<Goal>();

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    continue;
                }

                loadedGoals.Add(ParseGoal(lines[i]));
            }

            // Replace current data only after successful validation.
            _score = loadedScore;
            _goals = loadedGoals;

            Console.WriteLine("\nGoals loaded successfully!");
            Console.WriteLine($"Goals restored: {_goals.Count}");
            Console.WriteLine($"Score restored: {_score:N0}");
        }
        catch (Exception ex) when (
            ex is IOException ||
            ex is UnauthorizedAccessException ||
            ex is FormatException ||
            ex is ArgumentException ||
            ex is NotSupportedException)
        {
            Console.WriteLine($"\nUnable to load goals: {ex.Message}");
            Console.WriteLine("Your existing goals have been preserved.");
        }
    }

    // Reconstructs the appropriate derived goal class.
    private Goal ParseGoal(string line)
    {
        string[] sections = line.Split(':', 2);

        if (sections.Length != 2)
        {
            throw new FormatException("Invalid goal format.");
        }

        string type = sections[0];
        string[] fields = sections[1].Split('|');

        if (fields.Length < 3)
        {
            throw new FormatException("Missing goal information.");
        }

        string name = fields[0];
        string description = fields[1];

        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(description))
        {
            throw new FormatException("Invalid goal name or description.");
        }

        int points = ParseNumber(fields[2], 1, 1000000);

        switch (type)
        {
            case "SimpleGoal":
                if (fields.Length != 4 ||
                    !bool.TryParse(fields[3], out bool isComplete))
                {
                    throw new FormatException("Invalid simple goal.");
                }

                return new SimpleGoal(
                    name, description, points, isComplete);

            case "EternalGoal":
                if (fields.Length != 3)
                {
                    throw new FormatException("Invalid eternal goal.");
                }

                return new EternalGoal(
                    name, description, points);

            case "ChecklistGoal":
                if (fields.Length != 6)
                {
                    throw new FormatException("Invalid checklist goal.");
                }

                int target = ParseNumber(
                    fields[3], 1, 1000000);

                int bonus = ParseNumber(
                    fields[4], 0, 1000000);

                int amountCompleted = ParseNumber(
                    fields[5], 0, target);

                return new ChecklistGoal(
                    name, description, points,
                    target, bonus, amountCompleted);

            default:
                throw new FormatException(
                    $"Unknown goal type: {type}");
        }
    }

    // Validates numerical values from saved files.
    private int ParseNumber(
        string input, int minimum, int maximum)
    {
        if (!int.TryParse(input, out int value) ||
            value < minimum ||
            value > maximum)
        {
            throw new FormatException(
                $"Invalid numerical value: {input}");
        }

        return value;
    }

    // Creativity feature: comprehensive player dashboard.
    public void DisplayDashboard()
    {
        int totalGoals = _goals.Count;
        int completedGoals = 0;
        int eternalGoals = 0;
        int simpleGoals = 0;
        int checklistGoals = 0;

        foreach (Goal goal in _goals)
        {
            if (goal is EternalGoal)
            {
                eternalGoals++;
            }
            else if (goal is SimpleGoal)
            {
                simpleGoals++;
            }
            else if (goal is ChecklistGoal)
            {
                checklistGoals++;
            }

            // Polymorphism determines completion status.
            if (goal.IsComplete())
            {
                completedGoals++;
            }
        }

        int completableGoals = totalGoals - eternalGoals;
        int outstandingGoals = completableGoals - completedGoals;

        double completionRate = completableGoals > 0
            ? (double)completedGoals / completableGoals
            : 0;

        int achievements =
            _achievementManager.GetAchievementCount(_score);

        Console.WriteLine("\n========================================");
        Console.WriteLine("           PLAYER DASHBOARD");
        Console.WriteLine("========================================");

        Console.WriteLine("\nPLAYER PROFILE");
        Console.WriteLine("----------------------------------------");

        Console.WriteLine($"Total XP: {_score:N0}");

        _achievementManager.DisplayLevelProgress(_score);

        Console.WriteLine("\nGOAL STATISTICS");
        Console.WriteLine("----------------------------------------");

        Console.WriteLine($"Total goals: {totalGoals}");
        Console.WriteLine($"Simple goals: {simpleGoals}");
        Console.WriteLine($"Checklist goals: {checklistGoals}");
        Console.WriteLine($"Ongoing eternal goals: {eternalGoals}");
        Console.WriteLine($"Completed goals: {completedGoals}");
        Console.WriteLine($"Outstanding goals: {outstandingGoals}");

        Console.WriteLine("\nGOAL COMPLETION PROGRESS");
        Console.WriteLine("----------------------------------------");

        if (completableGoals == 0)
        {
            Console.WriteLine("No completable goals created yet.");
        }
        else
        {
            Console.WriteLine(
                $"Completed: {completedGoals}/{completableGoals}");

            Console.WriteLine(
                CreateProgressBar(completionRate));
        }

        Console.WriteLine(
            "Eternal goals are excluded from completion calculations.");

        Console.WriteLine("\nACHIEVEMENT PROGRESS");
        Console.WriteLine("----------------------------------------");

        Console.WriteLine($"Achievements unlocked: {achievements}/6");

        Console.WriteLine(
            CreateProgressBar((double)achievements / 6));

        Console.WriteLine("\nMOTIVATIONAL MESSAGE");
        Console.WriteLine("----------------------------------------");

        Console.WriteLine(GetMotivationalMessage());

        Console.WriteLine("========================================");
    }

    // Generates reusable dashboard progress bars.
    private string CreateProgressBar(double progress)
    {
        progress = Math.Clamp(progress, 0.0, 1.0);

        int barLength = 20;
        int filledLength = (int)(progress * barLength);

        string filled = new string('#', filledLength);

        string empty = new string(
            '-', barLength - filledLength);

        return $"[{filled}{empty}] {progress:P0}";
    }

    // Returns a motivational message based on player level.
    private string GetMotivationalMessage()
    {
        int level = _achievementManager.GetLevel(_score);

        return level switch
        {
            1 => "Every great journey begins with a single step.",
            2 => "Consistency today creates excellence tomorrow.",
            3 => "Faith, discipline and perseverance build character.",
            4 => "Excellence is not a destination. It is a daily commitment.",
            5 => "Your purpose grows stronger with every accomplishment.",
            6 => "Greatness is achieved through a lifetime of dedication.",
            _ => "Keep moving forward."
        };
    }

    // Validates numerical input.
    private int ReadInteger(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(prompt);

            string input = Console.ReadLine()
                ?? throw new EndOfStreamException(
                    "Input stream closed.");

            if (int.TryParse(input, out int value)
                && value >= minimum
                && value <= maximum)
            {
                return value;
            }

            Console.WriteLine(
                $"Invalid input. Enter a number between {minimum} and {maximum}.");
        }
    }

    // Validates text and protects the save-file format.
    private string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            string input = (Console.ReadLine()
                ?? throw new EndOfStreamException(
                    "Input stream closed.")).Trim();

            if (!string.IsNullOrWhiteSpace(input)
                && !input.Contains('|'))
            {
                return input;
            }

            Console.WriteLine(
                "Enter valid text without the pipe (|) character.");
        }
    }
}
