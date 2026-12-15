namespace PixelApp.Services;

public sealed class ProductImageService
{
    private const int MaxWidth = 300;
    private const int MaxHeight = 200;
    private const string PlaceholderFile = "picture.png";

    public string ResourcesDirectory =>
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources");

    public string ImagesDirectory =>
        Path.Combine(ResourcesDirectory, "images");

    public string ResolveAbsolutePath(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            return Path.Combine(ResourcesDirectory, PlaceholderFile);

        var candidate = Path.Combine(
            ResourcesDirectory,
            relativePath.Replace('/', Path.DirectorySeparatorChar));

        return File.Exists(candidate)
            ? candidate
            : Path.Combine(ResourcesDirectory, PlaceholderFile);
    }

    public bool IsPlaceholder(string? relativePath) =>
        string.IsNullOrWhiteSpace(relativePath)
        || Path.GetFileName(relativePath).Equals(PlaceholderFile, StringComparison.OrdinalIgnoreCase);

    public string SaveResizedCopy(string sourceFilePath, string articule)
    {
        Directory.CreateDirectory(ImagesDirectory);

        var fileName = $"{Sanitize(articule)}_{DateTime.Now:yyyyMMddHHmmss}.png";
        var relative = Path.Combine("images", fileName).Replace('\\', '/');
        var absolute = Path.Combine(ImagesDirectory, fileName);

        using var source = Image.FromFile(sourceFilePath);
        using var resized = ResizeKeepingAspect(source, MaxWidth, MaxHeight);
        resized.Save(absolute, System.Drawing.Imaging.ImageFormat.Png);

        return relative;
    }

    public void TryDeleteUnused(string? relativePath, Func<string, int> usageCount)
    {
        if (IsPlaceholder(relativePath) || string.IsNullOrWhiteSpace(relativePath))
            return;

        if (usageCount(relativePath) > 0)
            return;

        var absolute = Path.Combine(
            ResourcesDirectory,
            relativePath.Replace('/', Path.DirectorySeparatorChar));

        if (File.Exists(absolute))
            File.Delete(absolute);
    }

    private static Image ResizeKeepingAspect(Image source, int maxWidth, int maxHeight)
    {
        var ratio = Math.Min((float)maxWidth / source.Width, (float)maxHeight / source.Height);
        ratio = Math.Min(ratio, 1f);

        var width = Math.Max(1, (int)Math.Round(source.Width * ratio));
        var height = Math.Max(1, (int)Math.Round(source.Height * ratio));

        var bitmap = new Bitmap(width, height);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
        graphics.DrawImage(source, 0, 0, width, height);
        return bitmap;
    }

    private static string Sanitize(string value)
    {
        foreach (var c in Path.GetInvalidFileNameChars())
            value = value.Replace(c, '_');
        return value;
    }
}
