namespace DecimalCalculator;

public partial class DecimalCalculatorForm
{
    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        txtAd.Clear();
        txtSayi1.Clear();
        txtSayi2.Clear();
        txtSifre.Clear();
        lblSonuc.Text = "";
        txtAd.Focus();
    }
}
