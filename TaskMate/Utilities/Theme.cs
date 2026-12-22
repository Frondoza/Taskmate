namespace TaskMate.Utilities;

/// <summary>The app's colors. Change them here to restyle every screen.</summary>
internal static class Theme
{
    public static readonly Color Accent = ColorTranslator.FromHtml("#FBAB57");
    public static readonly Color Cream = ColorTranslator.FromHtml("#FFF3E2");
    public static readonly Color Surface = Color.White;

    // Tints and shades of the two main colors.
    public static readonly Color AccentHover = ColorTranslator.FromHtml("#F59A3C");
    public static readonly Color AccentLight = ColorTranslator.FromHtml("#FDDDB5");
    public static readonly Color Line = ColorTranslator.FromHtml("#F3E0C6");
    public static readonly Color Text = ColorTranslator.FromHtml("#4A3320");
}
