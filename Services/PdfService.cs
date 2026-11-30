using DocumentProtectionWatermark.Models;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Pdf.Parsing;
using Syncfusion.Pdf.Security;
using Syncfusion.Drawing;

namespace DocumentProtectionWatermark.Services;

public class PdfService
{
    public byte[] ProtectAndWatermark(Stream input, OperationRequest r)
    {
        using var doc = new PdfLoadedDocument(input);

        if (r.ApplyWatermark)
        {
            var o = r.Watermark;
            foreach (PdfLoadedPage page in doc.Pages)
            {
                var g = page.Graphics;
                var font = new PdfStandardFont(PdfFontFamily.Helvetica, o.FontSize, PdfFontStyle.Bold);
                var brush = new PdfSolidBrush(new PdfColor(200, 0, 0));
                var size = font.MeasureString(o.Text);
                float w = page.Size.Width, h = page.Size.Height;

                g.Save();
                g.SetTransparency(o.Opacity);
                switch (o.Position)
                {
                    case WatermarkPosition.Horizontal:
                        g.DrawString(o.Text, font, brush, new PointF((w - size.Width) / 2, (h - size.Height) / 2));
                        break;
                    case WatermarkPosition.Tiled:
                        for (float y = 0; y < h; y += size.Height * 3)
                            for (float x = 0; x < w; x += size.Width * 1.3f)
                                g.DrawString(o.Text, font, brush, new PointF(x, y));
                        break;
                    default:
                        g.TranslateTransform(w / 2, h / 2);
                        g.RotateTransform(-45);
                        g.DrawString(o.Text, font, brush, new PointF(-size.Width / 2, -size.Height / 2));
                        break;
                }
                g.Restore();
            }
        }

        if (r.ApplyPassword && !string.IsNullOrEmpty(r.Password))
        {
            doc.Security.Algorithm = PdfEncryptionAlgorithm.AES;
            doc.Security.KeySize = PdfEncryptionKeySize.Key256Bit;
            doc.Security.UserPassword = r.Password;   // needed to open the file
            doc.Security.OwnerPassword = r.Password + "-owner"; // needed to change permissions
        }

        using var ms = new MemoryStream();
        doc.Save(ms);
        return ms.ToArray();
    }
}

