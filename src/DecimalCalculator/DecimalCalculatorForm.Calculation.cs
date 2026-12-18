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
                MessageBox.Show("Sıfıra bölme yapılamaz!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            MessageBox.Show("Lütfen geçerli sayı girin!", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (OverflowException)
        {
            MessageBox.Show("Sayı veya sonuç izin verilen aralığı aşıyor.",
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
