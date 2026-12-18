namespace QuickSum;

internal static class QuickSumApp
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new QuickSumForm());
    }
}
