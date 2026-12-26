using System.Globalization;

namespace CalculatorTools.Core;

/// <summary>Overflow-checked 32-bit integer addition.</summary>
public static class IntegerArithmetic
{
    public static CalculationOutcome Add(string? first, string? second, CultureInfo culture)
    {
        var status = NumberParser.TryParseInteger(first, culture, out var a);
        if (status != ParseStatus.Ok)
            return InputError(status, InputField.First);

        status = NumberParser.TryParseInteger(second, culture, out var b);
        if (status != ParseStatus.Ok)
            return InputError(status, InputField.Second);

        var sum = (long)a + b;
        if (sum is < int.MinValue or > int.MaxValue)
            return CalculationOutcome.Failure(Messages.ResultOutOfRange);

        return CalculationOutcome.Success(
            string.Create(culture, $"{a} + {b}"),
            sum.ToString(culture));
    }

    internal static CalculationOutcome InputError(ParseStatus status, InputField field) =>
        CalculationOutcome.Failure(
            status == ParseStatus.OutOfRange ? Messages.InputOutOfRange : Messages.InvalidNumber,
            field);
}
