using System;
using System.Linq;
using TotalScore.Services;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter numbers separated by commas (e.g. 1,2,3,4,5):");

        string input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Invalid input. Please enter a list of numbers.");
            return;
        }

        // Split and validate each item
        var parts = input.Split(',', StringSplitOptions.RemoveEmptyEntries);

        if (!parts.All(p => int.TryParse(p.Trim(), out _)))
        {
            Console.WriteLine("Invalid input. Only integers separated by commas are allowed.");
            return;
        }

        int[] numbers = parts.Select(p => int.Parse(p.Trim())).ToArray();

        // Calculate the score
        int score = CalculateScore.ComputeTotalScore(numbers);

        Console.WriteLine($"Total Score: {score}");
    }
}
