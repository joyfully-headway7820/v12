namespace PixelApp.Style;

public static class AppTheme
{
    public static readonly Color Background = ColorTranslator.FromHtml("#F2F7FA");
    public static readonly Color Accent = ColorTranslator.FromHtml("#245C78");
    public static readonly Color Text = Color.Black;
    public static readonly Color HighDiscount = ColorTranslator.FromHtml("#D9EAD3");
    public static readonly Color OutOfStock = ColorTranslator.FromHtml("#D9D9D9");
    public static readonly Color OldPrice = ColorTranslator.FromHtml("#C00000");

    public static readonly Font BodyFont = new("Arial", 12f);
    public static readonly Font TitleFont = new("Arial", 14f, FontStyle.Bold);
}
