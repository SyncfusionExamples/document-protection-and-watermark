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
            doc.Watermark = new TextWatermark(o.Text, "Arial", 0, 0) // 0 = auto-size to fit
            {
                Color = Color.Red,
                Semitransparent = o.Opacity < 1f,
                Layout = o.Position == WatermarkPosition.Horizontal ? WatermarkLayout.Horizontal : WatermarkLayout.Diagonal,
            };
        }

        if (r.HasPassword)
            doc.EncryptDocument(r.Password!);

        using var ms = new MemoryStream();
        doc.Save(ms, FormatType.Docx);
        return ms.ToArray();
    }
}

