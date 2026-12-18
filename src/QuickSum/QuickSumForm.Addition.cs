namespace QuickSum;

public partial class QuickSumForm
{
    private void btnTopla_Click(object? sender, EventArgs e)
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
            int s1 = Convert.ToInt32(txtSayi1.Text);
            int s2 = Convert.ToInt32(txtSayi2.Text);
            int toplam = checked(s1 + s2);
            lblSonuc.Text = "Toplam: " + toplam;
            MessageBox.Show($"Merhaba {txtAd.Text.Trim()}, toplam {toplam}.",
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
