using DocumentProtectionWatermark.Models;
using Syncfusion.XlsIO;

namespace DocumentProtectionWatermark.Services;

public class ExcelService
{
    private readonly string _watermarkPath;
    public ExcelService(IWebHostEnvironment env) => _watermarkPath = Path.Combine(env.WebRootPath, "excel-watermark.png");

    public byte[] ProtectAndWatermark(Stream input, OperationRequest r)
    {
        using var engine = new ExcelEngine();
        IApplication app = engine.Excel;
        app.DefaultVersion = ExcelVersion.Xlsx;
        IWorkbook wb = app.Workbooks.Open(input);

        if (r.ApplyWatermark)
        {
            // The watermark is an image created once and stored in wwwroot, used as the worksheet background.
            byte[] image = File.ReadAllBytes(_watermarkPath);
            foreach (IWorksheet ws in wb.Worksheets)
                ws.PageSetup.BackgoundImage = Syncfusion.Drawing.Image.FromStream(new MemoryStream(image));
        }

        if (r.HasPassword)
            wb.PasswordToOpen = r.Password;

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        wb.Close();
        return ms.ToArray();
    }
}

