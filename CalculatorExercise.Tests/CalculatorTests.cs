using CalculatorExercise.Models;
using CalculatorExercise.Services;

namespace CalculatorExercise.Tests;

public sealed class CalculatorTests
{
    private readonly Calculator calculator = new();

    [Theory]
    [InlineData(Operator.Add, 2, 3, 5)]
    [InlineData(Operator.Subtract, 2, 3, 1)]
    [InlineData(Operator.Multiply, 2, 3, 6)]
    [InlineData(Operator.Divide, 2, 6, 3)]
    public void Calculate_AppliesEachSupportedOperation(
        Operator instructionOperator,
        decimal operationValue,
        decimal startingValue,
        decimal expectedResult)
    {
        var instructions = new[]
        {
            new Instruction(instructionOperator, operationValue),
            new Instruction(Operator.Apply, startingValue)
        };

        var result = calculator.Calculate(instructions);

        Assert.Equal(expectedResult, result);
    }

    [Fact]
    public void Calculate_AppliesInstructionsInFileOrderIgnoringMathematicalPrecedence()
    {
        var instructions = new[]
        {
            new Instruction(Operator.Add, 2m),
            new Instruction(Operator.Multiply, 3m),
            new Instruction(Operator.Apply, 3m)
        };

        var result = calculator.Calculate(instructions);

        Assert.Equal(15m, result);
    }

    [Fact]
    public void Calculate_ReturnsTheApplyValueWhenThereAreNoOperations()
    {
        var result = calculator.Calculate([new Instruction(Operator.Apply, 7m)]);

        Assert.Equal(7m, result);
    }

    [Fact]
    public void Calculate_ThrowsWhenDividingByZero()
    {
        var instructions = new[]
        {
            new Instruction(Operator.Divide, 0m),
            new Instruction(Operator.Apply, 5m)
        };

        Assert.Throws<DivideByZeroException>(() => calculator.Calculate(instructions));
    }

    [Fact]
    public void Calculate_ThrowsForAnEmptyInstructionList()
    {
        Assert.Throws<ArgumentException>(() => calculator.Calculate([]));
    }

    [Fact]
    public void Calculate_ThrowsWhenTheFinalInstructionIsNotApply()
    {
        var instructions = new[]
        {
            new Instruction(Operator.Apply, 3m),
            new Instruction(Operator.Add, 2m)
        };

        Assert.Throws<ArgumentException>(() => calculator.Calculate(instructions));
    }

    [Fact]
    public void Calculate_ThrowsWhenApplyAppearsBeforeTheFinalInstruction()
    {
        var instructions = new[]
        {
            new Instruction(Operator.Apply, 3m),
            new Instruction(Operator.Add, 2m),
            new Instruction(Operator.Apply, 4m)
        };

        Assert.Throws<InvalidOperationException>(() => calculator.Calculate(instructions));
    }
}
