namespace QuickSum;

public partial class QuickSumForm
{
    private void btnTopla_Click(object? sender, EventArgs e)
    {
        lblSonuc.ForeColor = Color.Teal;
        TextBox? activeInput = txtSayi1;
        try
        {
            int s1 = Convert.ToInt32(txtSayi1.Text);
            activeInput = txtSayi2;
            int s2 = Convert.ToInt32(txtSayi2.Text);
            activeInput = null;
            int toplam = checked(s1 + s2);
            lblSonuc.Text = "Toplam: " + toplam;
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
