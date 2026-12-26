using System.Globalization;
using CalculatorTools.Core;

namespace CalculatorTools.Core.Tests;

public class ArithmeticTests
{
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

    [Theory]
    [InlineData(Operation.Add, "16,5")]
    [InlineData(Operation.Subtract, "8,5")]
    [InlineData(Operation.Multiply, "50,0")]
    [InlineData(Operation.Divide, "3,125")]
    public void Calculate_AllOperations_FormatResult(Operation operation, string expected)
    {
        var outcome = DecimalArithmetic.Calculate("12,5", "4", operation, Turkish);

        Assert.True(outcome.IsSuccess);
        Assert.Equal(expected, outcome.Result);
    }

    [Fact]
    public void Calculate_DivideByZero_BlamesSecondInput()
    {
        var outcome = DecimalArithmetic.Calculate("1", "0", Operation.Divide, Turkish);

        Assert.Equal(Messages.DivideByZero, outcome.Error);
        Assert.Equal(InputField.Second, outcome.InvalidInput);
    }

    [Fact]
    public void Calculate_Overflow_ReportsResultRange()
    {
        var max = decimal.MaxValue.ToString(Turkish);

        var outcome = DecimalArithmetic.Calculate(max, max, Operation.Add, Turkish);

        Assert.Equal(Messages.ResultOutOfRange, outcome.Error);
        Assert.Equal(InputField.None, outcome.InvalidInput);
    }

    [Fact]
    public void Add_Integers_ReturnsExpressionAndResult()
    {
        var outcome = IntegerArithmetic.Add("125", "75", Turkish);

        Assert.Equal("125 + 75", outcome.Expression);
        Assert.Equal("200", outcome.Result);
    }

    [Theory]
    [InlineData("2147483647", "1")]
    [InlineData("-2147483648", "-1")]
    public void Add_IntegerOverflow_ReportsResultRange(string first, string second) =>
        Assert.Equal(Messages.ResultOutOfRange, IntegerArithmetic.Add(first, second, Turkish).Error);

    [Fact]
    public void Add_InvalidSecondInput_BlamesSecondInput() =>
        Assert.Equal(InputField.Second, IntegerArithmetic.Add("1", "x", Turkish).InvalidInput);
}
