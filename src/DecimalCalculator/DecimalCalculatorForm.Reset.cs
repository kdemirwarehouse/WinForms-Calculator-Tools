namespace DecimalCalculator;

public partial class DecimalCalculatorForm
{
    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        txtSayi1.Clear();
        txtSayi2.Clear();
        lblSonuc.Text = "";
        txtSayi1.Focus();
    }
}
