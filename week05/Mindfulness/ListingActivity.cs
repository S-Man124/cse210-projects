using System;
using System.Diagnostics;
using System.Text;
using System.Threading;

public class ListingActivity : Activity
{
    private readonly string[] _prompts =
    {
        "Who are people that you appreciate?",
        "What are personal strengths of yours?",
        "Who are people that you have helped this week?",
        "When have you felt the Holy Ghost this month?",
        "Who are some of your personal heroes?"
    };

    public ListingActivity()
        : base("Listing",
            "This activity will help you reflect on the good things in your life " +
            "by having you list as many things as you can in a certain area.")
    {
    }

    public void Run()
    {
        if (Console.IsInputRedirected)
        {
            Console.WriteLine("Please run the Listing Activity in an interactive terminal.");
            return;
        }

        if (!DisplayStartingMessage())
        {
            return;
        }

        string prompt = _prompts[Random.Shared.Next(_prompts.Length)];
        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine();
        Console.WriteLine($"  --- {prompt} ---");
        Console.WriteLine();
        Console.Write("You may begin in: ");
        ShowCountdown(5);
        Console.WriteLine();

        int count = CountResponses();
        Console.WriteLine($"You listed {count} item(s)!");

        DisplayEndingMessage();
    }

    private int CountResponses()
    {
        int count = 0;
        var response = new StringBuilder();
        TimeSpan duration = TimeSpan.FromSeconds(GetDuration());

        Console.Write("> ");
        Stopwatch timer = Stopwatch.StartNew();

        while (timer.Elapsed < duration)
        {
            // Check for a key before reading so the timer can expire during typing.
            if (!Console.KeyAvailable)
            {
                Thread.Sleep(25);
                continue;
            }

            ConsoleKeyInfo key = Console.ReadKey(intercept: true);

            if (key.Key == ConsoleKey.Enter)
            {
                // Count only nonblank responses submitted with Enter.
                if (!string.IsNullOrWhiteSpace(response.ToString()))
                {
                    count++;
                }

                response.Clear();
                Console.WriteLine();
                Console.Write("> ");
            }
            else if (key.Key == ConsoleKey.Backspace && response.Length > 0)
            {
                response.Length--;
                Console.Write("\b \b");
            }
            else if (!char.IsControl(key.KeyChar))
            {
                response.Append(key.KeyChar);
                Console.Write(key.KeyChar);
            }
        }

        Console.WriteLine();
        return count;
    }
}