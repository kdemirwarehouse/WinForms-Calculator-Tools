namespace QuickSum;

public partial class QuickSumForm
{
    private void btnCikis_Click(object? sender, EventArgs e)
    {
        DialogResult sonuc = MessageBox.Show("Çıkmak istiyor musunuz?",
            "Onay", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
        if (sonuc == DialogResult.OK)
            this.Close();
    }
}
