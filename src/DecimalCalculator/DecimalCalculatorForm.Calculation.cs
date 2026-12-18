namespace DecimalCalculator;

public partial class DecimalCalculatorForm
{
    private void Hesapla(char islem)
    {
        lblSonuc.ForeColor = Color.Teal;
        TextBox? activeInput = txtSayi1;
        try
        {
            decimal a = Convert.ToDecimal(txtSayi1.Text);
            activeInput = txtSayi2;
            decimal b = Convert.ToDecimal(txtSayi2.Text);
            activeInput = null;
            if (islem == '/' && b == 0)
            {
                ShowError("S?f?ra b?lme yap?lamaz.", txtSayi2);
                return;
            }
            decimal sonuc = islem switch
            {
                '+' => a + b,
                '-' => a - b,
                '*' => a * b,
                '/' => a / b,
                _ => throw new ArgumentException()
            };
            lblSonuc.Text = $"Sonuç: {sonuc}";
        }
        catch (FormatException)
        {
            ShowError("Ge?erli bir say? girin.", activeInput);
        }
        catch (OverflowException)
        {
            ShowError(activeInput is null ? "Sonu? say? aral???n? a??yor." : "Girilen say? aral?k d???nda.", activeInput);
        }
    }

    private void ShowError(string message, TextBox? input)
    {
        lblSonuc.ForeColor = Color.DarkRed;
        lblSonuc.Text = message;
        input?.Focus();
        input?.SelectAll();
    }
}
