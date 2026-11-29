using System;
using System.Diagnostics;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base("Breathing",
            "This activity will help you relax by walking you through breathing in and out slowly. " +
            "Clear your mind and focus on your breathing.")
    {
    }

    public void Run()
    {
        if (!DisplayStartingMessage())
        {
            return;
        }

        TimeSpan duration = TimeSpan.FromSeconds(GetDuration());
        Stopwatch timer = Stopwatch.StartNew();
        bool breatheIn = true;

        while (timer.Elapsed < duration)
        {
            int phaseSeconds = breatheIn ? 4 : 6;
            int secondsRemaining = (int)Math.Ceiling((duration - timer.Elapsed).TotalSeconds);
            int countdownSeconds = Math.Min(phaseSeconds, secondsRemaining);

            // Shorten the final countdown to fit the remaining session time.
            Console.Write(breatheIn ? "Breathe in... " : "Breathe out... ");
            ShowCountdown(countdownSeconds);
            Console.WriteLine();

            breatheIn = !breatheIn;
        }

        DisplayEndingMessage();
    }
}