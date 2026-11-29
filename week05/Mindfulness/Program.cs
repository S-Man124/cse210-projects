using System;

class Program
{
    static void Main(string[] args)
    {
        // Exceeds the core requirements: reflection questions are selected
        // in random order without repeats until every question has been used.

        while (true)
        {
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");

            var choice = Console.ReadLine();

            switch (choice?.Trim())
            {
                case "1":
                    Console.WriteLine();
                    new BreathingActivity().Run();
                    break;

                case "2":
                    Console.WriteLine();
                    new ReflectingActivity().Run();
                    break;

                case "3":
                    Console.WriteLine();
                    new ListingActivity().Run();
                    break;

                case "4":
                case null:
                    return;

                default:
                    Console.WriteLine("Please enter a number from 1 to 4.");
                    break;
            }

            Console.WriteLine();
        }
    }
}