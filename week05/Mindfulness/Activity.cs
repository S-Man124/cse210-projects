using System;
using System.Threading;

public class Activity
{
    private readonly string _name;
    private readonly string _description;
    private int _duration;

    protected Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    protected int GetDuration()
    {
        return _duration;
    }

    protected bool DisplayStartingMessage()
    {
        Console.WriteLine($"Welcome to the {_name} Activity.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();

        while (true)
        {
            Console.Write("How long, in seconds, would you like for your session? ");
            var input = Console.ReadLine();

            if (input == null)
            {
                return false;
            }

            if (int.TryParse(input, out int duration) && duration > 0)
            {
                _duration = duration;
                break;
            }

            Console.WriteLine("Please enter a positive whole number.");
        }

        Console.WriteLine();
        Console.WriteLine("Get ready...");
        ShowSpinner(3);
        Console.WriteLine();
        return true;
    }

    protected void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Well done!");
        ShowSpinner(2);
        Console.WriteLine();
        Console.WriteLine($"You have completed {_duration} seconds of the {_name} Activity.");
        ShowSpinner(3);
    }

    protected void ShowSpinner(int seconds)
    {
        char[] frames = { '|', '/', '-', '\\' };

        for (int frame = 0; frame < seconds * 4; frame++)
        {
            Console.Write(frames[frame % frames.Length]);
            Thread.Sleep(250);
            Console.Write("\b \b");
        }
    }

    protected void ShowCountdown(int seconds)
    {
        for (int remaining = seconds; remaining > 0; remaining--)
        {
            string number = remaining.ToString();
            Console.Write(number);
            Thread.Sleep(1000);

            // Clear the previous number before displaying the next one.
            foreach (char digit in number)
            {
                Console.Write("\b \b");
            }
        }
    }
}