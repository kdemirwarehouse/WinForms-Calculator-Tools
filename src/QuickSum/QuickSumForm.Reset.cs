namespace QuickSum;

public partial class QuickSumForm
{
    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        txtSayi1.Clear();
        txtSayi2.Clear();
        lblSonuc.Text = "";
        txtSayi1.Focus();
    }
}
