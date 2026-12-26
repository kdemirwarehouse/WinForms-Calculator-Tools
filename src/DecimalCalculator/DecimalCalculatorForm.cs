using System.Globalization;
using CalculatorTools.Core;
using CalculatorTools.WinForms;

namespace DecimalCalculator;

/// <summary>Adds, subtracts, multiplies and divides two decimal numbers.</summary>
public sealed class DecimalCalculatorForm : CalculatorForm
{
    public DecimalCalculatorForm(CalculationHistory history, Action<string>? copyToClipboard = null)
        : base("Hesap Makinesi", "Sonuç", history, copyToClipboard)
    {
        AddOperations(
            Create("btnTopla", "&Topla", Operation.Add),
            Create("btnCikar", "Çı&kar", Operation.Subtract),
            Create("btnCarp", "Ç&arp", Operation.Multiply),
            Create("btnBol", "&Böl", Operation.Divide));
    }

    private static OperationButton Create(string name, string text, Operation operation) => new(
        name,
        text,
        (first, second) => DecimalArithmetic.Calculate(first, second, operation, CultureInfo.CurrentCulture));
}
