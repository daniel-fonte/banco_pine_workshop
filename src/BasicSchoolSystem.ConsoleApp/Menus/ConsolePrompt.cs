using System.Globalization;

namespace BasicSchoolSystem.ConsoleApp.Menus;

/// <summary>Reads typed values from the console; every method returns <c>null</c> when the input ends.</summary>
public sealed class ConsolePrompt(TextReader input, TextWriter output)
{
    public string? ReadText(string label)
    {
        output.Write($"{label}: ");
        return input.ReadLine();
    }

    public int? ReadNumber(string label)
    {
        while (true)
        {
            var typedValue = ReadText(label);
            if (typedValue is null)
            {
                return null;
            }

            if (int.TryParse(typedValue.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var number))
            {
                return number;
            }

            output.WriteLine("Please type a whole number.");
        }
    }

    public int? ReadOption(string label, IReadOnlySet<int> validOptions)
    {
        while (true)
        {
            var number = ReadNumber(label);
            if (number is null || validOptions.Contains(number.Value))
            {
                return number;
            }

            output.WriteLine("Please choose one of the listed options.");
        }
    }
}
