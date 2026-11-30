using DocumentProtectionWatermark.Models;
using DocumentProtectionWatermark.Services;
using Microsoft.AspNetCore.Mvc;

namespace DocumentProtectionWatermark.Controllers;

[ApiController]
[Route("api")]
public class ApiController : ControllerBase
{
    private const string Docx = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
    private const string Xlsx = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    private readonly PdfService _pdf; private readonly WordService _word; private readonly ExcelService _excel;
    private readonly ImageWatermarkService _image; private readonly ZipService _zip;
    private readonly ConversionService _convert; private readonly SampleFileFactory _samples;

    public ApiController(PdfService pdf, WordService word, ExcelService excel, ImageWatermarkService image,
        ZipService zip, ConversionService convert, SampleFileFactory samples)
    { _pdf = pdf; _word = word; _excel = excel; _image = image; _zip = zip; _convert = convert; _samples = samples; }

    /// <summary>Runs the operation and returns the output document as a download.</summary>
    [HttpPost("{id}")]
    [RequestSizeLimit(60_000_000)]
    public IActionResult Run(string id, [FromForm] OperationRequest r)
    {
        if (FeatureCatalog.Find(id) is null) return NotFound();
        var feature = FeatureCatalog.Find(id)!;
        if (feature.ShowPassword && r.ApplyPassword && string.IsNullOrWhiteSpace(r.Password))
            return BadRequest(new { error = "Enter a password, or turn off password protection." });

        try
        {
            var result = Process(id, r);
            Response.Headers["X-File-Name"] = result.FileName;
            return File(result.Content, result.ContentType, result.FileName);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    private OperationResult Process(string id, OperationRequest r)
    {
        var file = r.Files.FirstOrDefault();
        bool useSample = r.UseSample || file is null;
        byte[] Input(Func<byte[]> sample) => useSample ? sample() : ReadAll(file!);
        string BaseName() => useSample ? "sample" : Path.GetFileNameWithoutExtension(file!.FileName);
        string suffix = r.HasPassword ? "-protected" : "-watermarked";

        switch (id)
        {
            case "protect-pdf":
                return new(_pdf.ProtectAndWatermark(new MemoryStream(Input(_samples.Pdf)), r), BaseName() + suffix + ".pdf", "application/pdf");

            case "protect-word":
                return new(_word.ProtectAndWatermark(new MemoryStream(Input(_samples.Word)), r), BaseName() + suffix + ".docx", Docx);

            case "protect-excel":
                return new(_excel.ProtectAndWatermark(new MemoryStream(Input(_samples.Excel)), r), BaseName() + suffix + ".xlsx", Xlsx);

            case "protect-image":
            {
                string ext = useSample ? ".png" : Path.GetExtension(file!.FileName).ToLowerInvariant();
                bool jpeg = ext is ".jpg" or ".jpeg";
                var img = Input(_samples.Image);
                if (r.ApplyWatermark) img = _image.Apply(new MemoryStream(img), r.Watermark, jpeg);
                if (!r.HasPassword)
                    return new(img, BaseName() + "-watermarked" + (jpeg ? ".jpg" : ".png"), jpeg ? "image/jpeg" : "image/png");
                // Images have no password of their own, so the image is delivered in a password-protected ZIP.
                var zip = _zip.Create(new[] { (BaseName() + (jpeg ? ".jpg" : ".png"), img) }, r.Password);
                return new(zip, BaseName() + "-protected.zip", "application/zip");
            }

            case "protect-zip":
            {
                var files = useSample
                    ? _samples.ZipContents().ToList()
                    : r.Files.Select(f => (f.FileName, ReadAll(f))).ToList();
                return new(_zip.Create(files, r.HasPassword ? r.Password : null), "protected.zip", "application/zip");
            }

            case "word-to-image":
                return Images(_convert.WordToImages(new MemoryStream(Input(_samples.Word)), r.MaxPages), BaseName());

            case "pdf-to-image":
                return Images(_convert.PdfToImages(new MemoryStream(Input(_samples.Pdf)), r.MaxPages), BaseName());
        }
        throw new InvalidOperationException("Unknown operation.");
    }

    private OperationResult Images(List<byte[]> pages, string name)
    {
        if (pages.Count == 0) throw new InvalidOperationException("No pages were rendered.");
        if (pages.Count == 1) return new(pages[0], name + ".png", "image/png");
        var zip = _zip.Create(pages.Select((p, i) => ($"{name}-page-{i + 1}.png", p)));
        return new(zip, name + "-pages.zip", "application/zip");
    }

    private static byte[] ReadAll(IFormFile f)
    {
        using var ms = new MemoryStream();
        f.CopyTo(ms);
        return ms.ToArray();
    }
}
