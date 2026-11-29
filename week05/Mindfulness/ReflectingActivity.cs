using System;
using System.Collections.Generic;
using System.Diagnostics;

public class ReflectingActivity : Activity
{
    private readonly string[] _prompts =
    {
        "Think of a time when you stood up for someone else.",
        "Think of a time when you did something really difficult.",
        "Think of a time when you helped someone in need.",
        "Think of a time when you did something truly selfless."
    };

    private readonly string[] _questions =
    {
        "Why was this experience meaningful to you?",
        "Have you ever done anything like this before?",
        "How did you get started?",
        "How did you feel when it was complete?",
        "What made this time different from other times when you were less successful?",
        "What is your favorite thing about this experience?",
        "What could you learn from this experience that applies to other situations?",
        "What did you learn about yourself through this experience?",
        "How can you keep this experience in mind in the future?"
    };

    public ReflectingActivity()
        : base("Reflecting",
            "This activity will help you reflect on times in your life when you have shown " +
            "strength and resilience. This will help you recognize the power you have and " +
            "how you can use it in other aspects of your life.")
    {
    }

    public void Run()
    {
        if (!DisplayStartingMessage())
        {
            return;
        }

        Console.WriteLine("Consider the following prompt:");
        Console.WriteLine();
        Console.WriteLine($"  --- {_prompts[Random.Shared.Next(_prompts.Length)]} ---");
        Console.WriteLine();
        Console.Write("When you have something in mind, press Enter to continue. ");

        if (Console.ReadLine() == null)
        {
            return;
        }

        Console.Write("Now reflect on the following questions. You may begin in: ");
        ShowCountdown(5);
        Console.WriteLine();
        Console.WriteLine();

        DisplayQuestions();
        DisplayEndingMessage();
    }

    private void DisplayQuestions()
    {
        const int secondsPerQuestion = 5;
        TimeSpan duration = TimeSpan.FromSeconds(GetDuration());
        List<string> remainingQuestions = new List<string>(_questions);
        Stopwatch timer = Stopwatch.StartNew();

        while (timer.Elapsed < duration)
        {
            if (remainingQuestions.Count == 0)
            {
                remainingQuestions.AddRange(_questions);
            }

            // Draw from the unused questions until every question has appeared.
            int index = Random.Shared.Next(remainingQuestions.Count);
            string question = remainingQuestions[index];
            remainingQuestions.RemoveAt(index);

            Console.Write($"> {question} ");
            int secondsRemaining = (int)Math.Ceiling((duration - timer.Elapsed).TotalSeconds);
            ShowSpinner(Math.Min(secondsPerQuestion, secondsRemaining));
            Console.WriteLine();
        }
    }
}