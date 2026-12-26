using CalculatorTools.Core;
using CalculatorTools.WinForms;

namespace QuickSum;

internal static class QuickSumApp
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        AppHost.Run(() => new QuickSumForm(
            new CalculationHistory(JsonHistoryStore.ForApplication("quicksum"))));
    }
}
