using System.Globalization;

namespace CalculatorTools.Core;

public enum Operation
{
    Add,
    Subtract,
    Multiply,
    Divide,
}

/// <summary>The four basic operations on <see cref="decimal"/> values.</summary>
public static class DecimalArithmetic
{
    public static CalculationOutcome Calculate(
        string? first, string? second, Operation operation, CultureInfo culture)
    {
        var status = NumberParser.TryParseDecimal(first, culture, out var a);
        if (status != ParseStatus.Ok)
            return IntegerArithmetic.InputError(status, InputField.First);

        status = NumberParser.TryParseDecimal(second, culture, out var b);
        if (status != ParseStatus.Ok)
            return IntegerArithmetic.InputError(status, InputField.Second);

        if (operation == Operation.Divide && b == 0)
            return CalculationOutcome.Failure(Messages.DivideByZero, InputField.Second);

        try
        {
            var (symbol, result) = operation switch
            {
                Operation.Add => ("+", a + b),
                Operation.Subtract => ("−", a - b),
                Operation.Multiply => ("×", a * b),
                Operation.Divide => ("÷", a / b),
                _ => throw new ArgumentOutOfRangeException(nameof(operation), operation, null),
            };

            return CalculationOutcome.Success(
                string.Create(culture, $"{a} {symbol} {b}"),
                result.ToString(culture));
        }
        catch (OverflowException)
        {
            return CalculationOutcome.Failure(Messages.ResultOutOfRange);
        }
    }
}
