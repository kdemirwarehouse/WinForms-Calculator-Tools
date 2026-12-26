using System.Globalization;

namespace CalculatorTools.Core;

public enum ParseStatus
{
    Ok,
    Invalid,
    OutOfRange,
}

/// <summary>Strict, culture-aware number parsing.</summary>
public static class NumberParser
{
    public static ParseStatus TryParseInteger(string? text, CultureInfo culture, out int value)
    {
        ArgumentNullException.ThrowIfNull(culture);

        if (int.TryParse(text, NumberStyles.Integer, culture, out value))
            return ParseStatus.Ok;

        var digits = StripSign((text ?? "").Trim(), culture.NumberFormat);
        return IsDigits(digits) ? ParseStatus.OutOfRange : ParseStatus.Invalid;
    }

    /// <remarks>
    /// Unlike <see cref="decimal.Parse(string)"/>, group separators are accepted only between
    /// groups of three digits. With Turkish settings "12.5" is rejected instead of being read as 125.
    /// </remarks>
    public static ParseStatus TryParseDecimal(string? text, CultureInfo culture, out decimal value)
    {
        ArgumentNullException.ThrowIfNull(culture);

        value = 0;
        var format = culture.NumberFormat;
        var trimmed = (text ?? "").Trim();
        var parts = StripSign(trimmed, format).Split(format.NumberDecimalSeparator);
        if (parts.Length > 2)
            return ParseStatus.Invalid;

        var whole = parts[0];
        var fraction = parts.Length == 2 ? parts[1] : "";
        var wellFormed = (whole.Length > 0 || fraction.Length > 0)
            && (whole.Length == 0 || IsGroupedDigits(whole, format.NumberGroupSeparator))
            && (fraction.Length == 0 || IsDigits(fraction));
        if (!wellFormed)
            return ParseStatus.Invalid;

        const NumberStyles styles = NumberStyles.AllowLeadingSign
            | NumberStyles.AllowDecimalPoint
            | NumberStyles.AllowThousands;
        return decimal.TryParse(trimmed, styles, culture, out value)
            ? ParseStatus.Ok
            : ParseStatus.OutOfRange;
    }

    private static string StripSign(string text, NumberFormatInfo format)
    {
        foreach (var sign in new[] { format.NegativeSign, format.PositiveSign })
        {
            if (text.StartsWith(sign, StringComparison.Ordinal))
                return text[sign.Length..];
        }

        return text;
    }

    private static bool IsDigits(string text) => text.Length > 0 && text.All(char.IsAsciiDigit);

    private static bool IsGroupedDigits(string text, string separator)
    {
        if (separator.Length == 0)
            return IsDigits(text);

        var groups = text.Split(separator);
        if (groups.Length == 1)
            return IsDigits(text);

        return groups[0].Length <= 3
            && IsDigits(groups[0])
            && groups.Skip(1).All(group => group.Length == 3 && IsDigits(group));
    }
}
