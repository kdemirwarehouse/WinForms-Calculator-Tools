using System.Globalization;
using CalculatorTools.Core;
using CalculatorTools.WinForms;

namespace QuickSum;

/// <summary>Adds two signed 32-bit integers.</summary>
public sealed class QuickSumForm : CalculatorForm
{
    public QuickSumForm(CalculationHistory history, Action<string>? copyToClipboard = null)
        : base("Hızlı Toplama", "Toplam", history, copyToClipboard)
    {
        AddOperations(new OperationButton(
            "btnTopla",
            "&Topla",
            (first, second) => IntegerArithmetic.Add(first, second, CultureInfo.CurrentCulture)));
    }
}
