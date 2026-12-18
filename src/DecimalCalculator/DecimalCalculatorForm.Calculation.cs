namespace DecimalCalculator;

public partial class DecimalCalculatorForm
{
    private void Hesapla(char islem)
    {
        lblSonuc.Text = "";
        if (string.IsNullOrWhiteSpace(txtAd.Text))
        {
            MessageBox.Show("Ad giriniz!", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtAd.Focus();
            return;
        }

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
            MessageBox.Show($"Merhaba {txtAd.Text.Trim()}, sonuç {sonuc}.",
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
