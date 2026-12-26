using System.Globalization;
using System.Reflection;
using System.Runtime.ExceptionServices;
using CalculatorTools.Core;
using DecimalCalculator;
using QuickSum;

namespace CalculatorTools.WinForms.Tests;

public class FormTests
{
    [Fact]
    public void QuickSum_Add_ShowsSumAndRecordsHistory() => OnUiThread(
        history => new QuickSumForm(history),
        form =>
        {
            Enter(form, "125", "75");
            Click(form, "btnTopla");

            Assert.Equal("Toplam: 200", Find<Label>(form, "lblSonuc").Text);
            Assert.Equal("125 + 75 = 200", Find<ListBox>(form, "lstGecmis").Items[0]);
        });

    [Theory]
    [InlineData("btnTopla", "Sonuç: 16,5")]
    [InlineData("btnCikar", "Sonuç: 8,5")]
    [InlineData("btnCarp", "Sonuç: 50,0")]
    [InlineData("btnBol", "Sonuç: 3,125")]
    public void DecimalCalculator_Buttons_ShowResult(string button, string expected) => OnUiThread(
        history => new DecimalCalculatorForm(history),
        form =>
        {
            Enter(form, "12,5", "4");
            Click(form, button);

            Assert.Equal(expected, Find<Label>(form, "lblSonuc").Text);
        });

    [Fact]
    public void InvalidInput_ShowsErrorAndSelectsIt() => OnUiThread(
        history => new DecimalCalculatorForm(history),
        form =>
        {
            Enter(form, "1", "12.5");
            Click(form, "btnTopla");

            Assert.Equal(Messages.InvalidNumber, Find<Label>(form, "lblSonuc").Text);
            Assert.Equal("12.5", Find<TextBox>(form, "txtSayi2").SelectedText);
            Assert.Empty(Find<ListBox>(form, "lstGecmis").Items);
        });

    [Fact]
    public void Clear_ResetsInputsButKeepsHistory() => OnUiThread(
        history => new QuickSumForm(history),
        form =>
        {
            Enter(form, "1", "2");
            Click(form, "btnTopla");
            Click(form, "btnTemizle");

            Assert.Empty(Find<TextBox>(form, "txtSayi1").Text);
            Assert.Empty(Find<Label>(form, "lblSonuc").Text);
            Assert.Single(Find<ListBox>(form, "lstGecmis").Items);

            Click(form, "btnGecmisiSil");

            Assert.Empty(Find<ListBox>(form, "lstGecmis").Items);
        });

    [Fact]
    public void Copy_SendsLastResultToClipboard()
    {
        string? copied = null;
        OnUiThread(
            history => new QuickSumForm(history, text => copied = text),
            form =>
            {
                Enter(form, "2", "3");
                Click(form, "btnTopla");
                Click(form, "btnKopyala");
            });

        Assert.Equal("5", copied);
    }

    [Fact]
    public void Shortcuts_WorkFromTheKeyboard()
    {
        string? copied = null;
        OnUiThread(
            history => new DecimalCalculatorForm(history, text => copied = text),
            form =>
            {
                Enter(form, "6", "7");
                PressAlt(form, 'a');
                Assert.Equal("Sonuç: 42", Find<Label>(form, "lblSonuc").Text);

                Press(form, "ProcessCmdKey", new Message(), Keys.Control | Keys.Shift | Keys.C);

                PressAlt(form, '2');
                Assert.True(Find<TextBox>(form, "txtSayi2").Focused);

                var history = Find<ListBox>(form, "lstGecmis");
                history.Focus();
                history.SelectedIndex = 0;
                Press(form, "ProcessCmdKey", new Message(), Keys.Enter);
                Assert.Equal("42", Find<TextBox>(form, "txtSayi1").Text);
                Assert.Empty(Find<TextBox>(form, "txtSayi2").Text);
            });

        Assert.Equal("42", copied);
    }

    private static void PressAlt(Form form, char key) => Press(form, "ProcessDialogChar", key);

    // Keyboard handlers are protected, and real key presses would need the window in the foreground.
    private static void Press(Form form, string method, params object[] arguments) =>
        typeof(Form).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(form, arguments);

    private static void Enter(Form form, string first, string second)
    {
        Find<TextBox>(form, "txtSayi1").Text = first;
        Find<TextBox>(form, "txtSayi2").Text = second;
    }

    private static void Click(Form form, string button) => Find<Button>(form, button).PerformClick();

    private static T Find<T>(Form form, string name)
        where T : Control =>
        Assert.IsType<T>(Assert.Single(form.Controls.Find(name, searchAllChildren: true)));

    // WinForms controls need a single-threaded apartment, which xUnit threads are not.
    private static void OnUiThread(Func<CalculationHistory, Form> create, Action<Form> test)
    {
        ExceptionDispatchInfo? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
                using var form = create(new CalculationHistory(new MemoryStore()));
                form.ShowInTaskbar = false;
                form.Opacity = 0;
                form.Show();
                test(form);
            }
            catch (Exception exception)
            {
                failure = ExceptionDispatchInfo.Capture(exception);
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        failure?.Throw();
    }

    private sealed class MemoryStore : IHistoryStore
    {
        public IReadOnlyList<HistoryEntry> Load() => [];

        public bool Save(IReadOnlyList<HistoryEntry> entries) => true;
    }
}
