using CalculatorExercise.Services;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: dotnet run --project calculator_exercise -- <instruction-file-path>");
    return 1;
}

try
{
    var parser = new InstructionFileParser();
    var calculator = new Calculator();
    var instructions = parser.Parse(args[0]);
    var result = calculator.Calculate(instructions);

    Console.WriteLine(result);
    return 0;
}
catch (Exception exception) when (
    exception is ArgumentException or
    FormatException or
    IOException or
    DivideByZeroException or
    InvalidOperationException)
{
    Console.Error.WriteLine($"Error: {exception.Message}");
    return 1;
}
