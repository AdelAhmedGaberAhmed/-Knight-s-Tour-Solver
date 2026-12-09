namespace KnightTour.ConsoleApp;

/// <summary>Reads validated input from the console.</summary>
internal static class ConsoleInput
{
    /// <summary>Asks until the user types a whole number between min and max (inclusive).</summary>
    /// <exception cref="EndOfStreamException">The input was closed before a valid number was typed.</exception>
    public static int ReadNumber(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write($"{prompt} ({min}-{max}): ");

            string input = Console.ReadLine()
                ?? throw new EndOfStreamException("No more input is available.");

            if (int.TryParse(input, out int number) && number >= min && number <= max)
            {
                return number;
            }

            Console.WriteLine($"Invalid input. Please enter a whole number from {min} to {max}.");
        }
    }
}
