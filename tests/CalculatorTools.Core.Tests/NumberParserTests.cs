using System.Globalization;
using CalculatorTools.Core;

namespace CalculatorTools.Core.Tests;

public class NumberParserTests
{
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

    [Theory]
    [InlineData("12,5", "12.5")]
    [InlineData("-0,25", "-0.25")]
    [InlineData(" +7 ", "7")]
    [InlineData(",5", "0.5")]
    [InlineData("1.234.567,8", "1234567.8")]
    public void TryParseDecimal_ValidTurkishInput_ReturnsValue(string text, string expected)
    {
        Assert.Equal(ParseStatus.Ok, NumberParser.TryParseDecimal(text, Turkish, out var value));
        Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), value);
    }

    [Theory]
    [InlineData("12.5")]
    [InlineData("1.00.000")]
    [InlineData("1,2,3")]
    [InlineData("abc")]
    [InlineData("-")]
    [InlineData("")]
    [InlineData(null)]
    public void TryParseDecimal_MalformedInput_IsInvalid(string? text) =>
        Assert.Equal(ParseStatus.Invalid, NumberParser.TryParseDecimal(text, Turkish, out _));

    [Fact]
    public void TryParseDecimal_TooLarge_IsOutOfRange() =>
        Assert.Equal(ParseStatus.OutOfRange, NumberParser.TryParseDecimal(new string('9', 40), Turkish, out _));

    [Theory]
    [InlineData("42", ParseStatus.Ok)]
    [InlineData("-2147483648", ParseStatus.Ok)]
    [InlineData("2147483648", ParseStatus.OutOfRange)]
    [InlineData("1,5", ParseStatus.Invalid)]
    [InlineData("", ParseStatus.Invalid)]
    public void TryParseInteger_ReportsStatus(string text, ParseStatus expected) =>
        Assert.Equal(expected, NumberParser.TryParseInteger(text, Turkish, out _));
}
