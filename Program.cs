using DocumentProtectionWatermark.Services;

var builder = WebApplication.CreateBuilder(args);

// Register the Syncfusion license key (set Syncfusion:LicenseKey in appsettings.json or user-secrets).
// Without a key the SDK still works but adds an evaluation banner/watermark to generated files.
var licenseKey = Environment.GetEnvironmentVariable("SYNCFUSION_LICENSE_KEY")
                 ?? builder.Configuration["Syncfusion:LicenseKey"];
if (!string.IsNullOrWhiteSpace(licenseKey))
    Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(licenseKey);

builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<ImageWatermarkService>();
builder.Services.AddSingleton<PdfService>();
builder.Services.AddSingleton<WordService>();
builder.Services.AddSingleton<ExcelService>();
builder.Services.AddSingleton<ZipService>();
builder.Services.AddSingleton<ConversionService>();
builder.Services.AddSingleton<SampleFileFactory>();
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(o => o.MultipartBodyLengthLimit = 60_000_000);

const string BasePath = "/document-protection-and-watermark";

var app = builder.Build();
app.UsePathBase(BasePath);
app.UseStaticFiles();
app.UseRouting();
// Opening the site root goes to the first page under the base path.
app.MapGet("/", (HttpContext c) => Results.Redirect(c.Request.PathBase.HasValue ? c.Request.PathBase + "/protect-pdf" : BasePath + "/protect-pdf"));
app.MapControllers();
app.Run();
