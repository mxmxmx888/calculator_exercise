using CalculatorExercise.Models;

namespace CalculatorExercise.Services;

public class Calculator
{
    // Starts from apply and runs the earlier instructions from top to bottom.
    public decimal Calculate(IReadOnlyList<Instruction> instructions)
    {
        ArgumentNullException.ThrowIfNull(instructions);

        if (instructions.Count == 0)
        {
            throw new ArgumentException("No instructions to apply.", nameof(instructions));
        }

        if (instructions[^1].Operator != Operator.Apply)
        {
            throw new ArgumentException("The final instruction must be apply <number>.", nameof(instructions));
        }

        var result = instructions[^1].Value;

        for (var index = 0; index < instructions.Count - 1; index++)
        {
            result = ApplyOperation(result, instructions[index]);
        }

        return result;
    }

    // Applies one arithmetic instruction to the current result.
    private static decimal ApplyOperation(decimal currentValue, Instruction instruction)
    {
        return instruction.Operator switch
        {
            Operator.Add => currentValue + instruction.Value,
            Operator.Subtract => currentValue - instruction.Value,
            Operator.Multiply => currentValue * instruction.Value,
            Operator.Divide when instruction.Value == 0 => throw new DivideByZeroException("Cannot divide by zero."),
            Operator.Divide => currentValue / instruction.Value,
            _ => throw new InvalidOperationException($"{instruction.Operator} cannot be applied as a calculation operation.")
        };
    }
}
