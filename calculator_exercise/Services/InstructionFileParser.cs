using System.Globalization;
using CalculatorExercise.Models;

namespace CalculatorExercise.Services;

public class InstructionFileParser
{
    // Turns an instruction file into a clean list that calculator can work with.
    public IReadOnlyList<Instruction> Parse(string filePath)
    {
        var instructions = new List<Instruction>();
        var lines = Load(filePath);

        for (var index = 0; index < lines.Length; index++)
        {
            var line = lines[index];

            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var parts = Extract(line, index + 1);
            instructions.Add(Validate(parts, index + 1));
        }

        ValidateSequence(instructions);
        return instructions;
    }

    // Reads all of the raw lines before starting to interpret them.
    private static string[] Load(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("An instruction file path is required.", nameof(filePath));
        }

        return File.ReadAllLines(filePath);
    }

    // Splits one line into its operator text and number text.
    private static (string OperatorText, string NumberText) Extract(string line, int lineNumber)
    {
        var parts = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length != 2)
        {
            throw new FormatException($"Line {lineNumber} must contain an operator and a number.");
        }

        return (parts[0], parts[1]);
    }

    // Checks both parts of a line and creates a typed instruction from them.
    private static Instruction Validate(
        (string OperatorText, string NumberText) parts,
        int lineNumber)
    {
        var instructionOperator = parts.OperatorText.ToLowerInvariant() switch
        {
            "add" => Operator.Add,
            "subtract" => Operator.Subtract,
            "multiply" => Operator.Multiply,
            "divide" => Operator.Divide,
            "apply" => Operator.Apply,
            _ => throw new FormatException($"Line {lineNumber} contains an unknown operator: '{parts.OperatorText}'.")
        };

        if (!decimal.TryParse(
                parts.NumberText,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out var value))
        {
            throw new FormatException($"Line {lineNumber} contains an invalid number: '{parts.NumberText}'.");
        }

        return new Instruction(instructionOperator, value);
    }

    // Makes sure apply appears once, at the end of the file.
    private static void ValidateSequence(IReadOnlyList<Instruction> instructions)
    {
        if (instructions.Count == 0)
        {
            throw new FormatException("The instruction file must contain at least an apply instruction.");
        }

        if (instructions[^1].Operator != Operator.Apply)
        {
            throw new FormatException("The final instruction must be apply <number>.");
        }

        for (var index = 0; index < instructions.Count - 1; index++)
        {
            if (instructions[index].Operator == Operator.Apply)
            {
                throw new FormatException("Apply may only appear as the final instruction.");
            }
        }
    }
}
