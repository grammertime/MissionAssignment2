using System;

internal class Program
{
    private static void WelcomeMsg()
    {
        Console.WriteLine("Welcome to the dice throwing simulator!");
    }

    private static int AskRolls()
    {
        Console.Write("How many dice rolls would you like to simulate? ");
        return int.Parse(Console.ReadLine()!);
    }

    private static void DisplayResults(int[] counts, int totalRolls)
    {
        Console.WriteLine("\nDICE ROLLING SIMULATION RESULTS");
        Console.WriteLine("Each '*' represents 1% of the total number of rolls.");
        Console.WriteLine("Total number of rolls = " + totalRolls + ".\n");

        for (int i = 0; i < counts.Length; i++)
        {
            int sum = i + 2;
            int percentage = (int)Math.Round(counts[i] * 100.0 / totalRolls);
            int starsCount = Math.Clamp(percentage, 0, 100);
            string stars = new string('*', starsCount);

            Console.WriteLine($"{sum,2}: {stars}");
        }
    }

    private static void GoodbyeMsg()
    {
        Console.WriteLine("\nThank you for using the dice throwing simulator. Goodbye!");
    }

    private static void Main()
    {
        WelcomeMsg();
        int rolls = AskRolls();

        int[] results = DiceSimulator.Simulate(rolls);
        DisplayResults(results, rolls);

        GoodbyeMsg();
    }
}