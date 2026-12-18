namespace DecimalCalculator;

internal static class DecimalCalculatorApp
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new DecimalCalculatorForm());
    }
}
