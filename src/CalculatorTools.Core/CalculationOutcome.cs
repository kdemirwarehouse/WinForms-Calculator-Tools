namespace CalculatorTools.Core;

/// <summary>Identifies the input that caused an error.</summary>
public enum InputField
{
    None,
    First,
    Second,
}

/// <summary>Either a formatted result or an error message.</summary>
public sealed record CalculationOutcome
{
    private CalculationOutcome()
    {
    }

    public bool IsSuccess => Error is null;

    public string Result { get; private init; } = "";

    public string Expression { get; private init; } = "";

    public string? Error { get; private init; }

    public InputField InvalidInput { get; private init; }

    public static CalculationOutcome Success(string expression, string result) =>
        new() { Expression = expression, Result = result };

    public static CalculationOutcome Failure(string error, InputField invalidInput = InputField.None) =>
        new() { Error = error, InvalidInput = invalidInput };
}
