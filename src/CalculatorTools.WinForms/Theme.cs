namespace CalculatorTools.WinForms;

/// <summary>Colours for the light and dark Windows themes.</summary>
internal static class Theme
{
    private static bool Dark => Application.IsDarkModeEnabled;

    public static Color Accent => Dark ? Color.FromArgb(79, 209, 197) : Color.Teal;

    public static Color PrimaryButton => Color.Teal;

    public static Color Background => Dark ? Color.FromArgb(32, 32, 32) : Color.White;

    public static Color Surface => Dark ? Color.FromArgb(38, 52, 51) : Color.FromArgb(230, 245, 244);

    public static Color Text => Dark ? Color.FromArgb(240, 240, 240) : Color.FromArgb(25, 25, 25);

    public static Color Error => Dark ? Color.FromArgb(255, 138, 128) : Color.DarkRed;
}
