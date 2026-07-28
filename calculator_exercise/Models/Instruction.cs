namespace CalculatorExercise.Models;

public enum Operator
{
    Add,
    Subtract,
    Multiply,
    Divide,
    Apply
}

public sealed record Instruction(Operator Operator, decimal Value);
