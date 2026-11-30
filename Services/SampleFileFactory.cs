using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Syncfusion.XlsIO;
using SkiaSharp;

namespace DocumentProtectionWatermark.Services;

/// <summary>Creates small sample files on demand so the demo runs without uploads.</summary>
public class SampleFileFactory
{
    private const string Body = "This is a sample document used to demonstrate protection and watermarking with the Syncfusion Document SDK.";

    public byte[] Pdf()
    {
        using var doc = new PdfDocument();
        var title = new PdfStandardFont(PdfFontFamily.Helvetica, 22, PdfFontStyle.Bold);
        var body = new PdfStandardFont(PdfFontFamily.Helvetica, 12);
        for (int i = 1; i <= 2; i++)
        {
            var page = doc.Pages.Add();
            page.Graphics.DrawString($"Sample PDF - page {i}", title, PdfBrushes.Black, 40, 40);
            page.Graphics.DrawString(Body, body, PdfBrushes.Black, new Syncfusion.Drawing.RectangleF(40, 80, page.Size.Width - 80, 200));
        }
        using var ms = new MemoryStream();
        doc.Save(ms);
        return ms.ToArray();
    }

    public byte[] Word()
    {
        using var doc = new WordDocument();
        var section = doc.AddSection();
        section.AddParagraph().AppendText("Sample Word document").CharacterFormat.FontSize = 22;
        for (int i = 0; i < 6; i++) section.AddParagraph().AppendText(Body);
        using var ms = new MemoryStream();
        doc.Save(ms, FormatType.Docx);
        return ms.ToArray();
    }

    public byte[] Excel()
    {
        using var engine = new ExcelEngine();
        engine.Excel.DefaultVersion = ExcelVersion.Xlsx;
        var wb = engine.Excel.Workbooks.Create(1);
        var ws = wb.Worksheets[0];
        ws.Name = "Sales";
        ws["A1"].Text = "Region"; ws["B1"].Text = "Q1"; ws["C1"].Text = "Q2";
        string[] regions = { "North", "South", "East", "West" };
        for (int i = 0; i < regions.Length; i++)
        {
            ws[i + 2, 1].Text = regions[i];
            ws[i + 2, 2].Number = 1000 + i * 250;
            ws[i + 2, 3].Number = 1200 + i * 300;
        }
        ws.Range["A1:C1"].CellStyle.Font.Bold = true;
        ws.UsedRange.AutofitColumns();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public byte[] Image()
    {
        using var surface = SKSurface.Create(new SKImageInfo(1200, 800));
        var c = surface.Canvas;
        using var shader = SKShader.CreateLinearGradient(new SKPoint(0, 0), new SKPoint(1200, 800),
            new[] { new SKColor(0x1F, 0x6F, 0xEB), new SKColor(0x7B, 0x2F, 0xF7) }, SKShaderTileMode.Clamp);
        using var bg = new SKPaint { Shader = shader };
        c.DrawRect(0, 0, 1200, 800, bg);
        using var font = new SKFont(SKTypeface.FromFamilyName("Arial", SKFontStyle.Bold), 56);
        using var white = new SKPaint { Color = SKColors.White, IsAntialias = true };
        c.DrawText("Sample image", 60, 120, SKTextAlign.Left, font, white);
        using var data = surface.Snapshot().Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }

    public IEnumerable<(string Name, byte[] Data)> ZipContents()
    {
        yield return ("sample-image.png", Image());
        yield return ("sample-report.pdf", Pdf());
        yield return ("sample-notes.docx", Word());
    }
}


