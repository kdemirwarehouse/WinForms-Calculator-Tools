namespace DecimalCalculator;

public partial class DecimalCalculatorForm
{
    private void btnCikis_Click(object? sender, EventArgs e)
    {
        DialogResult sonuc = MessageBox.Show("Çıkmak istiyor musunuz?",
            "Onay", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
        if (sonuc == DialogResult.OK)
            this.Close();
    }
}
