using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocIORenderer;
using Syncfusion.PdfToImageConverter;

namespace DocumentProtectionWatermark.Services;

public class ConversionService
{
    /// <summary>Renders PDF pages to PNG with Syncfusion PdfToImageConverter.</summary>
    public List<byte[]> PdfToImages(Stream pdf, int maxPages)
    {
        var result = new List<byte[]>();
        using var converter = new PdfToImageConverter();
        converter.Load(pdf);
        int count = Math.Min(converter.PageCount, Math.Max(1, maxPages));
        for (int i = 0; i < count; i++)
        {
            using var png = converter.Convert(i, false, false);
            using var ms = new MemoryStream();
            png.CopyTo(ms);
            result.Add(ms.ToArray());
        }
        return result;
    }

    /// <summary>Renders Word pages to PNG with DocIORenderer.</summary>
    public List<byte[]> WordToImages(Stream docx, int maxPages)
    {
        var result = new List<byte[]>();
        using var doc = new WordDocument(docx, FormatType.Automatic);
        using var renderer = new DocIORenderer();
        Stream[] pages = doc.RenderAsImages();
        foreach (var page in pages.Take(Math.Max(1, maxPages)))
        {
            using var ms = new MemoryStream();
            page.CopyTo(ms);
            result.Add(ms.ToArray());
            page.Dispose();
        }
        return result;
    }
}
