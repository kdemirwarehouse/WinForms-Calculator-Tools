namespace DecimalCalculator;

public partial class DecimalCalculatorForm
{
    private void btnTopla_Click(object? sender, EventArgs e)
    {
        Hesapla('+');
    }

    private void btnCikar_Click(object? sender, EventArgs e)
    {
        Hesapla('-');
    }

    private void btnCarp_Click(object? sender, EventArgs e)
    {
        Hesapla('*');
    }

    private void btnBol_Click(object? sender, EventArgs e)
    {
        Hesapla('/');
    }
}
