using CalculatorTools.Core;

namespace CalculatorTools.WinForms;

/// <summary>An operation shown as a button; the first one is also run by Enter.</summary>
public sealed record OperationButton(
    string Name,
    string Text,
    Func<string, string, CalculationOutcome> Calculate);
