using SkiaSharp;

namespace DocumentProtectionWatermark.Services;

/// <summary>
/// Supplies the typeface used for image watermarks.
/// Linux servers and containers often have no fonts installed, and the SkiaSharp
/// "Linux.NoDependencies" native package cannot read system fonts at all, so text drawn
/// with a system font name such as "Arial" silently produces nothing.
/// To make the result the same on every OS, a font file in the app's Fonts folder is used first.
/// </summary>
public static class FontProvider
{
    private static readonly Lazy<SKTypeface> Cached = new(Load);

    /// <summary>Shared typeface. Do not dispose.</summary>
    public static SKTypeface Typeface => Cached.Value;

    private static SKTypeface Load()
    {
        // 1. Bundled font file (copied to the output and publish folders from the Fonts folder).
        string folder = Path.Combine(AppContext.BaseDirectory, "Fonts");
        if (Directory.Exists(folder))
        {
            foreach (var file in Directory.EnumerateFiles(folder).Where(f => f.EndsWith(".ttf", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".otf", StringComparison.OrdinalIgnoreCase)).OrderBy(f => f))
            {
                var typeface = SKTypeface.FromFile(file);
                if (HasGlyphs(typeface)) return typeface;
            }
        }

        // 2. System fonts (Windows, macOS, or Linux with fontconfig and fonts installed).
        foreach (var name in new[] { "Arial", "Liberation Sans", "DejaVu Sans", "Helvetica" })
        {
            var typeface = SKTypeface.FromFamilyName(name, SKFontStyle.Bold);
            if (HasGlyphs(typeface)) return typeface;
        }

        throw new InvalidOperationException(
            "No usable font was found for the image watermark. Add a .ttf or .otf file to the Fonts folder of the project " +
            "(it is copied to the output and publish folders), or install fonts on the server.");
    }

    private static bool HasGlyphs(SKTypeface? typeface)
    {
        if (typeface is null) return false;
        using var font = new SKFont(typeface, 20);
        return font.ContainsGlyph('A') && font.ContainsGlyph('a');
    }
}
