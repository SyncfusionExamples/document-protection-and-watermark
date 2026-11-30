namespace DocumentProtectionWatermark.Models;

public enum WatermarkPosition { Diagonal, Horizontal, Tiled }

/// <summary>Watermark settings shared by the PDF, Word and image samples.</summary>
public record WatermarkOptions(
    string Text = "CONFIDENTIAL",
    float Opacity = 0.3f,
    WatermarkPosition Position = WatermarkPosition.Diagonal,
    float FontSize = 60f);

/// <summary>A file produced by an operation, returned to the browser as a download.</summary>
public record OperationResult(byte[] Content, string FileName, string ContentType);

/// <summary>Form fields posted by the UI.</summary>
public class OperationRequest
{
    public List<IFormFile> Files { get; set; } = new();
    public bool UseSample { get; set; }
    public bool ApplyWatermark { get; set; } = true;
    public string WatermarkText { get; set; } = "CONFIDENTIAL";
    public float Opacity { get; set; } = 0.3f;
    public WatermarkPosition Position { get; set; } = WatermarkPosition.Diagonal;
    public float FontSize { get; set; } = 60f;
    public bool ApplyPassword { get; set; } = true;
    public string? Password { get; set; }
    public int MaxPages { get; set; } = 5;

    public bool HasPassword => ApplyPassword && !string.IsNullOrEmpty(Password);
    public WatermarkOptions Watermark => new(WatermarkText, Math.Clamp(Opacity, 0.05f, 1f), Position, FontSize);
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
    bool ShowOpacity = true,
    bool ShowTiled = true);

