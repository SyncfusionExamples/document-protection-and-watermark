using DocumentProtectionWatermark.Models;
using SkiaSharp;

namespace DocumentProtectionWatermark.Services;

/// <summary>Image watermarking with SkiaSharp (Syncfusion has no image-watermark API).</summary>
public class ImageWatermarkService
{
    public byte[] Apply(Stream input, WatermarkOptions o, bool asJpeg = false)
    {
        using var source = SKBitmap.Decode(input) ?? throw new InvalidOperationException("The file is not a supported image.");
        using var surface = SKSurface.Create(new SKImageInfo(source.Width, source.Height));
        var canvas = surface.Canvas;
        canvas.DrawBitmap(source, 0, 0, new SKSamplingOptions(SKFilterMode.Linear), null);
        DrawWatermark(canvas, source.Width, source.Height, o);
        using var image = surface.Snapshot();
        using var data = image.Encode(asJpeg ? SKEncodedImageFormat.Jpeg : SKEncodedImageFormat.Png, 92);
        return data.ToArray();
    }
    private static void DrawWatermark(SKCanvas canvas, int w, int h, WatermarkOptions o, SKColor? color = null)
    {
        // Scale the font to the image so the watermark is visible on both thumbnails and photos.
        float size = Math.Max(12f, o.FontSize * Math.Min(w, h) / 600f);
        using var typeface = SKTypeface.FromFamilyName("Arial", SKFontStyle.Bold);
        using var font = new SKFont(typeface, size);
        using var paint = new SKPaint
        {
            IsAntialias = true,
            Color = (color ?? SKColors.White).WithAlpha((byte)(o.Opacity * 255))
        };
        using var shadow = new SKPaint { IsAntialias = true, Color = SKColors.Black.WithAlpha((byte)(o.Opacity * 140)) };
        float textWidth = font.MeasureText(o.Text);

        void Draw(float cx, float cy, float angle)
        {
            canvas.Save();
            canvas.Translate(cx, cy);
            canvas.RotateDegrees(angle);
            canvas.DrawText(o.Text, -textWidth / 2 + 2, size / 3 + 2, SKTextAlign.Left, font, shadow);
            canvas.DrawText(o.Text, -textWidth / 2, size / 3, SKTextAlign.Left, font, paint);
            canvas.Restore();
        }

        switch (o.Position)
        {
            case WatermarkPosition.Horizontal: Draw(w / 2f, h / 2f, 0); break;
            case WatermarkPosition.Tiled:
                float stepX = textWidth * 1.15f, stepY = textWidth * 0.9f;
                int row = 0;
                for (float y = stepY / 2; y < h + stepY; y += stepY, row++)
                    for (float x = (row % 2) * stepX / 2; x < w + stepX; x += stepX)
                        Draw(x, y, -30);
                break;
            default: Draw(w / 2f, h / 2f, -(float)(Math.Atan2(h, w) * 180 / Math.PI)); break;
        }
    }
}




