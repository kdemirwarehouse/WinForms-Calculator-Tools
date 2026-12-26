using CalculatorTools.Core;
using CalculatorTools.WinForms;

namespace DecimalCalculator;

internal static class DecimalCalculatorApp
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        AppHost.Run(() => new DecimalCalculatorForm(
            new CalculationHistory(JsonHistoryStore.ForApplication("decimal-calculator"))));
    }
}
