using System.Globalization;

namespace DocumentProtectionWatermark.Models;

public enum WatermarkPosition { Diagonal, Horizontal, Tiled }

/// <summary>Watermark type selected on the Word page. None means no watermark.</summary>
public enum WatermarkType { None, Text, Picture }

/// <summary>Watermark settings shared by the PDF, Word and image samples.</summary>
public record WatermarkOptions(
    string Text = "CONFIDENTIAL",
    float Opacity = 0.3f,
    WatermarkPosition Position = WatermarkPosition.Diagonal,
    float FontSize = 60f);

/// <summary>Text watermark settings shared by the PDF, Word and image samples. Width/Height of 0 mean auto-size.</summary>
public record TextWatermarkOptions(
    string Text,
    WatermarkPosition Layout,
    float FontSize,
    float Width,
    float Height,
    bool SemiTransparent)
{
    // Used when the user leaves a field empty. The same values are pre-filled in the Word page.
    public const string DefaultText = "CONFIDENTIAL";
    public const float DefaultFontSize = 60f;
    public const float DefaultWidth = 500f;
    public const float DefaultHeight = 100f;

    public const float SemiTransparentOpacity = 0.3f;

    /// <summary>Opacity used by the PDF and image samples (Word has its own Semitransparent flag).</summary>
    public float Opacity => SemiTransparent ? SemiTransparentOpacity : 1f;

    /// <summary>Horizontal and vertical stretch that fits text of the given natural size into Width x Height (1 when auto).</summary>
    public (float X, float Y) ScaleFor(float naturalWidth, float naturalHeight)
    {
        if (Width <= 0 && Height <= 0) return (1f, 1f);
        float sx = Width > 0 ? Width / naturalWidth : 0f;
        float sy = Height > 0 ? Height / naturalHeight : 0f;
        if (sx == 0f) sx = sy;   // only a height was given: keep the proportions
        if (sy == 0f) sy = sx;   // only a width was given: keep the proportions
        return (sx, sy);
    }
}

/// <summary>Picture watermark settings. Scale is "Auto" or a percentage such as "150%".</summary>
public record PictureWatermarkOptions(byte[] Image, string Scale, bool Washout)
{
    /// <summary>The scale as a percentage (100 = original size), or null for Auto.</summary>
    public float? ScalePercent
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Scale) || Scale.Equals("Auto", StringComparison.OrdinalIgnoreCase)) return null;
            return float.TryParse(Scale.TrimEnd('%'), NumberStyles.Float, CultureInfo.InvariantCulture, out var p) && p > 0 ? p : null;
        }
    }
}

/// <summary>A file produced by an operation, returned to the browser as a download.</summary>
public record OperationResult(byte[] Content, string FileName, string ContentType);

/// <summary>Form fields posted by the UI.</summary>
public class OperationRequest
{
    public List<IFormFile> Files { get; set; } = new();
    public bool UseSample { get; set; }
    public bool ApplyWatermark { get; set; } = true;
    public string? WatermarkText { get; set; } = "CONFIDENTIAL";
    public float Opacity { get; set; } = 0.3f;
    public WatermarkPosition Position { get; set; } = WatermarkPosition.Diagonal;
    public float? FontSize { get; set; } = 60f;

    // Word page: watermark type and settings. The other pages ignore these.
    public WatermarkType WatermarkType { get; set; } = WatermarkType.None;
    public WatermarkPosition Layout { get; set; } = WatermarkPosition.Diagonal;
    public float? TextWidth { get; set; }
    public float? TextHeight { get; set; }
    public bool SemiTransparent { get; set; } = true;
    public IFormFile? PictureFile { get; set; }
    public string? PictureScale { get; set; } = "Auto";
    public bool Washout { get; set; }

    public bool ApplyPassword { get; set; } = true;
    public string? Password { get; set; }
    public int MaxPages { get; set; } = 5;

    public bool HasPassword => ApplyPassword && !string.IsNullOrEmpty(Password);
    public WatermarkOptions Watermark => new(WatermarkText ?? "CONFIDENTIAL", Math.Clamp(Opacity, 0.05f, 1f), Position, FontSize ?? 60f);

    /// <summary>Text watermark settings; empty or invalid values fall back to the defaults.</summary>
    public TextWatermarkOptions TextOptions => new(
        string.IsNullOrWhiteSpace(WatermarkText) ? TextWatermarkOptions.DefaultText : WatermarkText.Trim(),
        Layout,
        FontSize is > 0 ? FontSize.Value : TextWatermarkOptions.DefaultFontSize,
        TextWidth is > 0 ? TextWidth.Value : TextWatermarkOptions.DefaultWidth,
        TextHeight is > 0 ? TextHeight.Value : TextWatermarkOptions.DefaultHeight,
        SemiTransparent);

    /// <summary>Reads the uploaded picture. Call only when WatermarkType is Picture and PictureFile was validated.</summary>
    public PictureWatermarkOptions PictureOptions()
    {
        using var ms = new MemoryStream();
        PictureFile!.CopyTo(ms);
        return new(ms.ToArray(), PictureScale ?? "Auto", Washout);
    }
}

public record DocLink(string Label, string Url);

/// <summary>Describes one page of the demo; drives the sidebar, the form and the code snippet.</summary>
public record Feature(
    string Id,
    string Title,
    string Group,
    string Accept,
    string Library,
    string Description,
    bool Multiple,
    bool ShowWatermark,
    bool ShowWatermarkOptions,
    bool ShowPassword,
    bool ShowPages,
    DocLink[] Links,
    string Snippet,
    bool WatermarkTypes = false);   // true: show the Text/Picture watermark type selection (Word page)
