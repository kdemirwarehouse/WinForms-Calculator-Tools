namespace DecimalCalculator;

public partial class DecimalCalculatorForm
{
    private void Hesapla(char islem)
    {
        lblSonuc.Text = "";
        try
        {
            decimal a = Convert.ToDecimal(txtSayi1.Text);
            decimal b = Convert.ToDecimal(txtSayi2.Text);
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
            MessageBox.Show($"Sonuç: {sonuc}",
                "Sonuç", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
}
