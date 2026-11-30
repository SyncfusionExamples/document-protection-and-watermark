using DocumentProtectionWatermark.Models;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.Drawing;

// Syncfusion.DocIO.DLS also defines a WatermarkType enum, so the sample's own enum gets an alias.
using AppWatermarkType = DocumentProtectionWatermark.Models.WatermarkType;

namespace DocumentProtectionWatermark.Services;

public class WordService
{
    public byte[] ProtectAndWatermark(Stream input, OperationRequest r)
    {
        using var doc = new WordDocument(input, FormatType.Automatic);
        
        // Only the selected watermark type is applied; the other type's settings are ignored.
        switch (r.WatermarkType)
        {
            case AppWatermarkType.Text:
            {
                var o = r.TextOptions;
                doc.Watermark = new TextWatermark(o.Text, "Arial", (int)o.Width, (int)o.Height)
                {
                    Size = o.FontSize,
                    Color = Color.Red,
                    Semitransparent = o.SemiTransparent,
                    Layout = o.Layout == WatermarkPosition.Horizontal ? WatermarkLayout.Horizontal : WatermarkLayout.Diagonal,
                };
                break;
            }
            case AppWatermarkType.Picture:
            {
                var o = r.PictureOptions();
                var picture = new PictureWatermark { Washout = o.Washout };
                // Scale "Auto" keeps the default, which fits the picture on the page.
                if (o.ScalePercent is float percent)
                    picture.Scaling = percent;
                picture.LoadPicture(o.Image);
                doc.Watermark = picture;
                break;
            }
        }

        if (r.HasPassword)
            doc.EncryptDocument(r.Password!);

        using var ms = new MemoryStream();
        doc.Save(ms, FormatType.Docx);
        return ms.ToArray();
    }
}
