using System.Diagnostics;

namespace CalculatorTools.WinForms;

/// <summary>Shared startup: system colour mode and a last-resort error dialog.</summary>
public static class AppHost
{
    public static void Run(Func<Form> createForm)
    {
        ArgumentNullException.ThrowIfNull(createForm);

        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
        {
            Trace.TraceError(e.Exception.ToString());
            MessageBox.Show(
                "Beklenmeyen bir hata oluştu.\n\n" + e.Exception.Message,
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        };
        Application.SetColorMode(SystemColorMode.System);

        using var form = createForm();
        Application.Run(form);
    }
}
