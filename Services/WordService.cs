using DocumentProtectionWatermark.Models;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.Drawing;

namespace DocumentProtectionWatermark.Services;

public class WordService
{
    public byte[] ProtectAndWatermark(Stream input, OperationRequest r)
    {
        using var doc = new WordDocument(input, FormatType.Automatic);

        if (r.ApplyWatermark)
        {
            var o = r.Watermark;
            float size = Math.Clamp(o.FontSize, 10, 200);
            // TextWatermark(text, fontName, width, height): Word fits the text to this box, so its size follows the font size.
            var watermark = new TextWatermark(o.Text, "Arial", Math.Max(150, o.Text.Length * size * 0.6f), size * 1.4f)
            {
                Size = size,                  // font size
                Color = Color.Red,
                Semitransparent = true,       // Word supports on/off only, not a percentage
                Layout = o.Position == WatermarkPosition.Horizontal ? WatermarkLayout.Horizontal : WatermarkLayout.Diagonal,
            };
            doc.Watermark = watermark;
        }

        if (r.HasPassword)
            doc.EncryptDocument(r.Password!);

        using var ms = new MemoryStream();
        doc.Save(ms, FormatType.Docx);
        return ms.ToArray();
    }
}



