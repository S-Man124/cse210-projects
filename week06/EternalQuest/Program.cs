using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        /*
         * ETERNAL QUEST: PATH TO EXCELLENCE
         * Developer: Sibusiso Lawrence Manyoni
         *
         * CSE 210 - Week 06
         * Object-Oriented Programming: Polymorphism
         *
         * EXCEEDING REQUIREMENTS:
         *
         * 1. Implemented a six-level player ranking system.
         *
         * 2. Added six unlockable achievement badges
         *    based on accumulated experience points.
         *
         * 3. Implemented automatic level-up celebrations
         *    and achievement milestone notifications.
         *
         * 4. Added visual progress bars for checklist goals,
         *    player ranks and achievement progression.
         *
         * 5. Developed a comprehensive player dashboard
         *    displaying goal statistics, completion rates,
         *    player rankings and achievement progress.
         *
         * 6. Added dynamic motivational messages based
         *    on the player's current level.
         *
         * 7. Implemented duplicate reward protection
         *    for completed simple and checklist goals.
         *
         * 8. Added numerical and textual input validation.
         *
         * 9. Implemented save-file validation and error
         *    handling to protect existing player data.
         *
         * 10. Added safer file saving through temporary
         *     files and graceful end-of-input handling.
         *
         * The application demonstrates abstraction,
         * encapsulation, inheritance and polymorphism.
         */

        try
        {
            GoalManager manager = new GoalManager();

            manager.Start();
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine(
                "\nInput stream closed. Exiting Eternal Quest safely.");
        }
    }
}
