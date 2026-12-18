namespace QuickSum;

public partial class QuickSumForm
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
