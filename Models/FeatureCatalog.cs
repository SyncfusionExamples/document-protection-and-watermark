namespace DocumentProtectionWatermark.Models;

public static class FeatureCatalog
{
    private const string Pdf = "https://help.syncfusion.com/document-processing/pdf/pdf-library/net/";
    private const string Doc = "https://help.syncfusion.com/document-processing/word/";    

    public static readonly IReadOnlyList<Feature> All = new List<Feature>
    {
        new("protect-pdf", "PDF", "Protect and watermark", ".pdf", "Syncfusion PDF library",
            "Adds a text watermark and an AES 256-bit password to a PDF document.",
            false, true, true, true, false,
            new[]{ new DocLink("Protect PDF", Pdf + "working-with-security"), new DocLink("Watermark PDF", Pdf + "working-with-watermarks") },
"""
using var doc = new PdfLoadedDocument(inputStream);

// Watermark: draw semi-transparent text diagonally on every page
foreach (PdfLoadedPage page in doc.Pages)
{
    PdfGraphics g = page.Graphics;
    var font  = new PdfStandardFont(PdfFontFamily.Helvetica, 60, PdfFontStyle.Bold);
    var brush = new PdfSolidBrush(new PdfColor(200, 0, 0));
    SizeF size = font.MeasureString("CONFIDENTIAL");

    g.Save();
    g.SetTransparency(0.3f);
    g.TranslateTransform(page.Size.Width / 2, page.Size.Height / 2);
    g.RotateTransform(-45);
    g.DrawString("CONFIDENTIAL", font, brush, new PointF(-size.Width / 2, -size.Height / 2));
    g.Restore();
}

// Password: AES 256-bit
doc.Security.Algorithm     = PdfEncryptionAlgorithm.AES;
doc.Security.KeySize       = PdfEncryptionKeySize.Key256Bit;
doc.Security.UserPassword  = password;           // required to open
doc.Security.OwnerPassword = password + "-owner"; // required to change permissions

doc.Save(outputStream);
"""),
        new("protect-word", "Word", "Protect and watermark", ".docx,.doc", "Syncfusion DocIO library",
            "Adds a text watermark and a password to a Word document.",
            false, true, true, true, false,
            new[]{ new DocLink("Protect Word", Doc + "word-library/net/working-with-security"), new DocLink("Watermark Word", Doc + "word-library/net/applying-watermark") },
"""
using var doc = new WordDocument(inputStream, FormatType.Automatic);

// Watermark: text, font name, width and height of the watermark box
var watermark = new TextWatermark("CONFIDENTIAL", "Arial", 450, 100);
watermark.Size = 72;                         // font size
watermark.Color = Color.Red;
watermark.Layout = WatermarkLayout.Diagonal; // or Horizontal
watermark.Semitransparent = true;
doc.Watermark = watermark;

// Password
doc.EncryptDocument(password);

doc.Save(outputStream, FormatType.Docx);
""", ShowOpacity: false, ShowTiled: false),
        new("protect-excel", "Excel", "Protect and watermark", ".xlsx,.xls", "Syncfusion XlsIO library",
            "Applies a watermark image as the worksheet background and adds a password to an Excel workbook.",
            false, true, false, true, false,
            new[]{ new DocLink("Protect Excel", "https://help.syncfusion.com/document-processing/excel/excel-library/net/security#protect-workbook"), new DocLink("Watermark Excel", "https://support.syncfusion.com/kb/article/2712/how-to-insert-watermark-in-excel-document-in-c-vbnet") },
"""
using var engine = new ExcelEngine();
IApplication app = engine.Excel;
app.DefaultVersion = ExcelVersion.Xlsx;
IWorkbook workbook = app.Workbooks.Open(inputStream);

// Watermark: image stored in wwwroot/excel-watermark.png, used as the sheet background
foreach (IWorksheet sheet in workbook.Worksheets)
    sheet.PageSetup.BackgoundImage = Image.FromStream(watermarkImageStream);

// Password
workbook.PasswordToOpen = password;

workbook.SaveAs(outputStream);
workbook.Close();
"""),
        new("protect-image", "Image", "Protect and watermark", ".png,.jpg,.jpeg,.bmp", "SkiaSharp and Syncfusion Compression",
            "Draws a text watermark with SkiaSharp. With a password, the image is downloaded in an AES 256-bit password-protected ZIP.",
            false, true, true, true, false,
            new[]{ new DocLink("Protect ZIP", "https://help.syncfusion.com/document-processing/excel/excel-library/net/faqs/how-to-protect-the-zip-files-using-syncfusion-compression-base") },
"""
// Watermark with SkiaSharp
using var bitmap  = SKBitmap.Decode(inputStream);
using var surface = SKSurface.Create(new SKImageInfo(bitmap.Width, bitmap.Height));
SKCanvas canvas = surface.Canvas;
canvas.DrawBitmap(bitmap, 0, 0, new SKSamplingOptions(SKFilterMode.Linear), null);

using var font  = new SKFont(SKTypeface.FromFamilyName("Arial", SKFontStyle.Bold), 60);
using var paint = new SKPaint { IsAntialias = true, Color = SKColors.White.WithAlpha(77) };
float textWidth = font.MeasureText("CONFIDENTIAL");

canvas.Translate(bitmap.Width / 2f, bitmap.Height / 2f);
canvas.RotateDegrees(-30);
canvas.DrawText("CONFIDENTIAL", -textWidth / 2, 0, SKTextAlign.Left, font, paint);
byte[] png = surface.Snapshot().Encode(SKEncodedImageFormat.Png, 92).ToArray();

// Password: deliver the image in an AES 256-bit protected ZIP
var zip = new ZipArchive();
zip.AddItem(new ZipArchiveItem(zip, "image.png", new MemoryStream(png), true, Syncfusion.Compression.FileAttributes.Normal));
zip.Protect(password, EncryptionAlgorithm.AES256);
zip.Save(outputStream, true);
zip.Close();
"""),
        new("protect-zip", "ZIP", "Protect and watermark", "*", "Syncfusion Compression library",
            "Adds the selected files to a ZIP archive protected with an AES 256-bit password.",
            true, false, false, true, false,
            new[]{ new DocLink("Protect ZIP", "https://help.syncfusion.com/document-processing/excel/excel-library/net/faqs/how-to-protect-the-zip-files-using-syncfusion-compression-base") },
"""
var zip = new ZipArchive();
foreach (var file in files)
    zip.AddItem(new ZipArchiveItem(zip, file.Name, new MemoryStream(file.Data), true, Syncfusion.Compression.FileAttributes.Normal));

// Password: AES 256-bit
zip.Protect(password, EncryptionAlgorithm.AES256);

zip.Save(outputStream, true);
zip.Close();
"""),
        new("word-to-image", "Word to image", "Convert", ".docx,.doc", "Syncfusion DocIO and DocIORenderer",
            "Renders each page of a Word document as a PNG image. Several pages are downloaded in a ZIP.",
            false, false, false, false, true,
            new[]{ new DocLink("Word to image", Doc + "conversions/word-to-image/overview#convert-word-to-image") },
"""
using var doc = new WordDocument(inputStream, FormatType.Automatic);
using var renderer = new DocIORenderer();

// One PNG stream per page
Stream[] pages = doc.RenderAsImages();
"""),
        new("pdf-to-image", "PDF to image", "Convert", ".pdf", "Syncfusion PdfToImageConverter",
            "Renders each page of a PDF document as a PNG image. Several pages are downloaded in a ZIP.",
            false, false, false, false, true,
            new[]{ new DocLink("PDF to image", "https://help.syncfusion.com/document-processing/pdf/conversions/pdf-to-image/net/convert-pdf-file-to-image-in-asp-net-core") },
"""
using var converter = new PdfToImageConverter();
converter.Load(inputStream);

for (int i = 0; i < converter.PageCount; i++)
{
    // One PNG stream per page
    Stream png = converter.Convert(i, keepTransparency: false, isSkipAnnotations: false);
}
"""),
    };

    public static Feature? Find(string id) => All.FirstOrDefault(f => f.Id == id);
}



