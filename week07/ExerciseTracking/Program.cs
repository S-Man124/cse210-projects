
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("========================================");
        Console.WriteLine("       EXERCISE TRACKING PROGRAM");
        Console.WriteLine("========================================");
        Console.WriteLine();

        List<Activity> activities = new List<Activity>();

        Running running = new Running(
            new DateTime(2026, 12, 10), 30, 4.8);

        Cycling cycling = new Cycling(
            new DateTime(2026, 12, 10), 45, 24.0);

        Swimming swimming = new Swimming(
            new DateTime(2026, 12, 10), 40, 30);

        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }

        Console.WriteLine();
        Console.WriteLine("========================================");
    }
}
