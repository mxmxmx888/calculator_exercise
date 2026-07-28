using CalculatorExercise.Models;
using CalculatorExercise.Services;

namespace CalculatorExercise.Tests;

public sealed class InstructionFileParserTests
{
    private readonly InstructionFileParser parser = new();

    [Fact]
    public void Parse_LoadsExtractsAndValidates_ValidInstructions()
    {
        using var file = new TemporaryInstructionFile(
            "add 2",
            "multiply 3",
            "apply 3");

        var instructions = parser.Parse(file.Path);

        Assert.Equal(
            [
                new Instruction(Operator.Add, 2m),
                new Instruction(Operator.Multiply, 3m),
                new Instruction(Operator.Apply, 3m)
            ],
            instructions);
    }

    [Fact]
    public void Parse_IgnoresBlankLinesAndExtraWhitespace()
    {
        using var file = new TemporaryInstructionFile(
            "",
            "  ADD     2  ",
            "\tdivide\t4",
            "   ",
            "apply 8");

        var instructions = parser.Parse(file.Path);

        Assert.Equal(
            [
                new Instruction(Operator.Add, 2m),
                new Instruction(Operator.Divide, 4m),
                new Instruction(Operator.Apply, 8m)
            ],
            instructions);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Parse_ThrowsForMissingFilePath(string filePath)
    {
        Assert.Throws<ArgumentException>(() => parser.Parse(filePath));
    }

    [Fact]
    public void Parse_ThrowsWhenALineDoesNotContainExactlyTwoParts()
    {
        using var file = new TemporaryInstructionFile("add 2 extra", "apply 3");

        var exception = Assert.Throws<FormatException>(() => parser.Parse(file.Path));

        Assert.Contains("Line 1", exception.Message);
    }

    [Fact]
    public void Parse_ThrowsForUnknownOperator()
    {
        using var file = new TemporaryInstructionFile("power 2", "apply 3");

        var exception = Assert.Throws<FormatException>(() => parser.Parse(file.Path));

        Assert.Contains("unknown operator", exception.Message);
    }

    [Fact]
    public void Parse_ThrowsForInvalidNumber()
    {
        using var file = new TemporaryInstructionFile("add not-a-number", "apply 3");

        var exception = Assert.Throws<FormatException>(() => parser.Parse(file.Path));

        Assert.Contains("invalid number", exception.Message);
    }

    [Fact]
    public void Parse_ThrowsForAnEmptyInstructionFile()
    {
        using var file = new TemporaryInstructionFile();

        var exception = Assert.Throws<FormatException>(() => parser.Parse(file.Path));

        Assert.Contains("at least an apply", exception.Message);
    }

    [Fact]
    public void Parse_ThrowsWhenApplyIsNotTheFinalInstruction()
    {
        using var file = new TemporaryInstructionFile("apply 3", "add 2");

        var exception = Assert.Throws<FormatException>(() => parser.Parse(file.Path));

        Assert.Contains("final instruction", exception.Message);
    }

    [Fact]
    public void Parse_ThrowsWhenApplyAppearsBeforeTheFinalInstruction()
    {
        using var file = new TemporaryInstructionFile("apply 3", "add 2", "apply 4");

        var exception = Assert.Throws<FormatException>(() => parser.Parse(file.Path));

        Assert.Contains("only appear as the final", exception.Message);
    }

    private sealed class TemporaryInstructionFile : IDisposable
    {
        public TemporaryInstructionFile(params string[] lines)
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"calculator-{Guid.NewGuid():N}.txt");
            File.WriteAllLines(Path, lines);
        }

        public string Path { get; }

        public void Dispose()
        {
            if (File.Exists(Path))
            {
                File.Delete(Path);
            }
        }
    }
}
