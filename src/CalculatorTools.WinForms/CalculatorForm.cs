using System.Runtime.InteropServices;
using System.Windows.Forms.Automation;
using CalculatorTools.Core;

namespace CalculatorTools.WinForms;

/// <summary>Layout and behaviour shared by both calculators.</summary>
public abstract class CalculatorForm : Form
{
    private const string SaveFailed = "Geçmiş diske kaydedilemedi.";

    private readonly CalculationHistory _history;
    private readonly Action<string> _copyToClipboard;
    private readonly string _resultCaption;

    private readonly TextBox _firstInput = CreateInput("txtSayi1", "1. sayı", 1);
    private readonly TextBox _secondInput = CreateInput("txtSayi2", "2. sayı", 3);
    private readonly TableLayoutPanel _operations = CreateRow("pnlIslemler", 4);
    private readonly Label _result = new()
    {
        Name = "lblSonuc",
        Dock = DockStyle.Fill,
        Height = 56,
        AutoEllipsis = true,
        TextAlign = ContentAlignment.MiddleCenter,
        Margin = new Padding(3, 12, 3, 12),
    };

    private readonly ListBox _historyList = new()
    {
        Name = "lstGecmis",
        Dock = DockStyle.Fill,
        IntegralHeight = false,
        HorizontalScrollbar = true,
        AccessibleName = "Hesaplama geçmişi",
        TabIndex = 7,
    };

    private string? _lastResult;

    protected CalculatorForm(
        string title,
        string resultCaption,
        CalculationHistory history,
        Action<string>? copyToClipboard)
    {
        ArgumentNullException.ThrowIfNull(history);
        _history = history;
        _resultCaption = resultCaption;
        _copyToClipboard = copyToClipboard ?? Clipboard.SetText;

        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Font = new Font("Segoe UI", 11F);
        BackColor = Theme.Background;
        ForeColor = Theme.Text;
        ClientSize = new Size(476, 600);
        MinimumSize = new Size(440, 560);
        StartPosition = FormStartPosition.CenterScreen;
        Text = title;

        Controls.Add(CreateLayout(title));
        CancelButton = (Button)Controls.Find("btnTemizle", searchAllChildren: true)[0];
        _result.Font = new Font(Font, FontStyle.Bold);
        _result.BackColor = Theme.Surface;
        _historyList.BackColor = Theme.Background;
        _historyList.ForeColor = Theme.Text;
        _historyList.DoubleClick += (_, _) => ReuseSelectedResult();
        ResumeLayout(false);
        PerformLayout();

        RefreshHistory();
    }

    protected void AddOperations(params OperationButton[] operations)
    {
        ArgumentNullException.ThrowIfNull(operations);

        foreach (var operation in operations)
        {
            var button = CreateButton(operation.Name, operation.Text, () => Calculate(operation));
            AddColumn(_operations, button);
            if (AcceptButton is null)
            {
                AcceptButton = button;
                button.Font = new Font(Font, FontStyle.Bold);
                button.BackColor = Theme.PrimaryButton;
                button.ForeColor = Color.White;
                button.FlatStyle = FlatStyle.Flat;
            }
        }
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == (Keys.Control | Keys.Shift | Keys.C))
        {
            CopyResult();
            return true;
        }

        if (keyData == Keys.Enter && _historyList.Focused)
        {
            ReuseSelectedResult();
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private TableLayoutPanel CreateLayout(string title)
    {
        var layout = new TableLayoutPanel
        {
            Name = "pnlAna",
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            Padding = new Padding(24, 16, 24, 20),
            BackColor = Theme.Background,
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var heading = new Label
        {
            Name = "lblBaslik",
            Text = title,
            AutoSize = true,
            Font = new Font("Segoe UI", 17F, FontStyle.Bold),
            ForeColor = Theme.Accent,
            Margin = new Padding(0, 0, 3, 16),
        };

        var inputs = new TableLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            Margin = new Padding(0),
            TabIndex = 0,
        };
        inputs.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        inputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        inputs.Controls.Add(CreateCaption("&1. Sayı:", 0), 0, 0);
        inputs.Controls.Add(_firstInput, 1, 0);
        inputs.Controls.Add(CreateCaption("&2. Sayı:", 2), 0, 1);
        inputs.Controls.Add(_secondInput, 1, 1);

        var actions = CreateRow("pnlEylemler", 5);
        AddColumn(actions, CreateButton("btnTemizle", "Te&mizle", ClearInputs));
        AddColumn(actions, CreateButton("btnKopyala", "Kop&yala", CopyResult));
        AddColumn(actions, CreateButton("btnCikis", "Çıkı&ş", ConfirmExit));

        var historyHeader = CreateRow("pnlGecmis", 6);
        historyHeader.ColumnCount = 2;
        historyHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        historyHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
        historyHeader.Controls.Add(new Label { Text = "Geçmiş", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        historyHeader.Controls.Add(CreateButton("btnGecmisiSil", "Geçmişi si&l", ClearHistory), 1, 0);

        Control[] rows = [heading, inputs, _operations, actions, _result, historyHeader, _historyList];
        layout.RowCount = rows.Length;
        for (var row = 0; row < rows.Length; row++)
        {
            layout.RowStyles.Add(rows[row] == _historyList
                ? new RowStyle(SizeType.Percent, 100)
                : new RowStyle(SizeType.AutoSize));
            layout.Controls.Add(rows[row], 0, row);
        }

        return layout;
    }

    private static TextBox CreateInput(string name, string accessibleName, int tabIndex) => new()
    {
        Name = name,
        AccessibleName = accessibleName,
        Anchor = AnchorStyles.Left | AnchorStyles.Right,
        Margin = new Padding(3, 7, 3, 7),
        TabIndex = tabIndex,
    };

    private static Label CreateCaption(string text, int tabIndex) => new()
    {
        Text = text,
        AutoSize = true,
        Anchor = AnchorStyles.Left,
        TabIndex = tabIndex,
    };

    private static TableLayoutPanel CreateRow(string name, int tabIndex) => new()
    {
        Name = name,
        AutoSize = true,
        Dock = DockStyle.Fill,
        RowCount = 1,
        ColumnCount = 0,
        Margin = new Padding(0, 4, 0, 0),
        TabIndex = tabIndex,
    };

    private static Button CreateButton(string name, string text, Action onClick)
    {
        var button = new Button
        {
            Name = name,
            Text = text,
            Dock = DockStyle.Fill,
            Height = 41,
        };
        button.Click += (_, _) => onClick();
        return button;
    }

    private static void AddColumn(TableLayoutPanel row, Control control)
    {
        control.TabIndex = row.ColumnCount;
        row.ColumnCount++;
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        row.Controls.Add(control, row.ColumnCount - 1, 0);

        foreach (ColumnStyle style in row.ColumnStyles)
            style.Width = 100F / row.ColumnCount;
    }

    private void Calculate(OperationButton operation)
    {
        var outcome = operation.Calculate(_firstInput.Text, _secondInput.Text);
        if (!outcome.IsSuccess)
        {
            _lastResult = null;
            ShowStatus(outcome.Error!, Theme.Error);
            var input = outcome.InvalidInput switch
            {
                InputField.First => _firstInput,
                InputField.Second => _secondInput,
                _ => null,
            };
            input?.Focus();
            input?.SelectAll();
            return;
        }

        _lastResult = outcome.Result;
        var saved = _history.Add(new HistoryEntry(outcome.Expression, outcome.Result, DateTimeOffset.Now));
        RefreshHistory();
        ShowStatus($"{_resultCaption}: {outcome.Result}", Theme.Accent);
        if (!saved)
            _result.Text += Environment.NewLine + SaveFailed;
    }

    private void ClearInputs()
    {
        _firstInput.Clear();
        _secondInput.Clear();
        _result.Text = "";
        _lastResult = null;
        _firstInput.Focus();
    }

    private void CopyResult()
    {
        if (_lastResult is null)
        {
            ShowStatus("Kopyalanacak sonuç yok.", Theme.Error);
            return;
        }

        try
        {
            _copyToClipboard(_lastResult);
            ShowStatus($"Kopyalandı: {_lastResult}", Theme.Accent);
        }
        catch (ExternalException)
        {
            ShowStatus("Pano şu anda kullanılamıyor.", Theme.Error);
        }
    }

    private void ClearHistory()
    {
        var saved = _history.Clear();
        RefreshHistory();
        if (!saved)
            ShowStatus(SaveFailed, Theme.Error);
    }

    private void ReuseSelectedResult()
    {
        var index = _historyList.SelectedIndex;
        if (index < 0 || index >= _history.Entries.Count)
            return;

        _firstInput.Text = _history.Entries[index].Result;
        _secondInput.Clear();
        _secondInput.Focus();
    }

    private void RefreshHistory()
    {
        _historyList.BeginUpdate();
        _historyList.Items.Clear();
        foreach (var entry in _history.Entries)
            _historyList.Items.Add($"{entry.Expression} = {entry.Result}");
        _historyList.EndUpdate();
    }

    private void ShowStatus(string message, Color color)
    {
        _result.ForeColor = color;
        _result.Text = message;

        // Lets screen readers announce the outcome without moving focus.
        _result.AccessibilityObject.RaiseAutomationNotification(
            AutomationNotificationKind.ActionCompleted,
            AutomationNotificationProcessing.ImportantMostRecent,
            message);
    }

    private void ConfirmExit()
    {
        var answer = MessageBox.Show(
            this,
            "Çıkmak istiyor musunuz?",
            "Onay",
            MessageBoxButtons.OKCancel,
            MessageBoxIcon.Question);
        if (answer == DialogResult.OK)
            Close();
    }
}
