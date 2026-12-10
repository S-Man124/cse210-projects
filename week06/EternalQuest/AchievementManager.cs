using System;

public class AchievementManager
{
    // Private arrays store ranking thresholds and titles.
    private readonly int[] _rankThresholds =
    {
        0, 500, 1000, 2500, 5000, 10000
    };

    private readonly string[] _rankNames =
    {
        "Seeker",
        "Disciple",
        "Warrior of Faith",
        "Champion",
        "Guardian of Purpose",
        "Eternal Conqueror"
    };

    // Achievement thresholds and badge names.
    private readonly int[] _achievementThresholds =
    {
        100, 500, 1000, 2500, 5000, 10000
    };

    private readonly string[] _achievementNames =
    {
        "First Step",
        "Committed",
        "Goal Master",
        "Excellence",
        "Unstoppable",
        "Legendary"
    };

    // Determines the player's current level.
    public int GetLevel(int score)
    {
        int level = 1;

        for (int i = 0; i < _rankThresholds.Length; i++)
        {
            if (score >= _rankThresholds[i])
            {
                level = i + 1;
            }
        }

        return level;
    }

    // Returns the player's current rank.
    public string GetRank(int score)
    {
        return _rankNames[GetLevel(score) - 1];
    }

    // Counts unlocked achievements.
    public int GetAchievementCount(int score)
    {
        int count = 0;

        foreach (int threshold in _achievementThresholds)
        {
            if (score >= threshold)
            {
                count++;
            }
        }

        return count;
    }

    // Displays progress towards the next rank.
    public void DisplayLevelProgress(int score)
    {
        int level = GetLevel(score);

        Console.WriteLine($"Level: {level}");
        Console.WriteLine($"Rank: {GetRank(score)}");

        if (level == _rankNames.Length)
        {
            Console.WriteLine(
                "[####################] 100%");

            Console.WriteLine(
                "Maximum rank achieved!");

            return;
        }

        int currentThreshold = _rankThresholds[level - 1];
        int nextThreshold = _rankThresholds[level];

        double progress =
            (double)(score - currentThreshold) /
            (nextThreshold - currentThreshold);

        progress = Math.Clamp(progress, 0.0, 1.0);

        int barLength = 20;
        int filledLength = (int)(progress * barLength);

        string filled = new string('#', filledLength);
        string empty = new string('-', barLength - filledLength);

        Console.WriteLine(
            $"[{filled}{empty}] {progress:P0}");

        Console.WriteLine(
            $"Next rank: {_rankNames[level]}");

        Console.WriteLine(
            $"Points remaining: {nextThreshold - score:N0}");
    }

    // Displays all available achievements.
    public void DisplayAchievements(int score)
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine("           ACHIEVEMENT BADGES");
        Console.WriteLine("========================================");

        for (int i = 0; i < _achievementNames.Length; i++)
        {
            bool unlocked =
                score >= _achievementThresholds[i];

            string status = unlocked
                ? "[UNLOCKED]"
                : "[LOCKED]";

            Console.WriteLine(
                $"{status} {_achievementNames[i]}");

            Console.WriteLine(
                $"    Required XP: {_achievementThresholds[i]:N0}");
        }

        Console.WriteLine(
            $"\nAchievements unlocked: {GetAchievementCount(score)}/{_achievementNames.Length}");
    }

    // Celebrates newly reached milestones.
    public void CheckMilestones(int previousScore, int newScore)
    {
        int previousLevel = GetLevel(previousScore);
        int newLevel = GetLevel(newScore);

        if (newLevel > previousLevel)
        {
            Console.WriteLine("\n********************************");
            Console.WriteLine("          LEVEL UP!");
            Console.WriteLine("********************************");

            Console.WriteLine(
                $"Congratulations! You reached Level {newLevel}.");

            Console.WriteLine(
                $"New rank: {GetRank(newScore)}");
        }

        for (int i = 0; i < _achievementThresholds.Length; i++)
        {
            if (previousScore < _achievementThresholds[i]
                && newScore >= _achievementThresholds[i])
            {
                Console.WriteLine("\nACHIEVEMENT UNLOCKED!");

                Console.WriteLine(
                    $"Badge: {_achievementNames[i]}");
            }
        }
    }
}
