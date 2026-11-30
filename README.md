# Document Protection and Watermarking Using Syncfusion .NET Document SDK

An ASP.NET Core (.NET 10) sample that uses the Syncfusion .NET Document SDK ([PDF](https://www.syncfusion.com/document-sdk/net-pdf-library/), [Word](https://www.syncfusion.com/document-sdk/net-word-library), [Excel](https://www.syncfusion.com/document-sdk/net-excel-library) and Compression libraries) to add watermarks and passwords to PDF, Word, Excel, image, and ZIP files, and to convert Word and PDF pages to images. It includes a web UI.

## Pages

All pages are served under `/document-protection-and-watermark/`.

- Home (`/`): redirects to the PDF page.
- PDF (`/protect-pdf`): add a text watermark and an AES 256-bit password.
- Word (`/protect-word`): add a text watermark and a password.
- Excel (`/protect-excel`): add a watermark image as the worksheet background and a password.
- Image (`/protect-image`): add a text watermark with SkiaSharp. With a password, the image downloads in an AES 256-bit password-protected ZIP.
- ZIP (`/protect-zip`): add files to an AES 256-bit password-protected ZIP.
- Word to image (`/word-to-image`): render each page as a PNG image.
- PDF to image (`/pdf-to-image`): render each page as a PNG image.

Each page lets you upload a file or use a built-in sample file, then download the output with the Apply (or Convert) button. A "View code" section shows the API calls used, with links to the Syncfusion documentation.

## Features

- PDF: text watermark with transparency and rotation using `PdfGraphics`, and AES 256-bit encryption with `PdfDocument.Security`.
- Word: `TextWatermark` and password protection with `WordDocument.EncryptDocument`.
- Excel: watermark image set as the sheet background through `PageSetup`, and password protection with `IWorkbook.PasswordToOpen`.
- Image: text watermark drawn with SkiaSharp (diagonal, horizontal or tiled).
- ZIP: AES 256-bit password protection with `ZipArchive.Protect` from Syncfusion Compression.
- Word to image: `DocIORenderer` renders each page.
- PDF to image: `PdfToImageConverter` renders each page.

## Project structure

| Path | Purpose |
|---|---|
| `Program.cs` | Service registration, license registration, base path (`/document-protection-and-watermark`). |
| `Controllers/ApiController.cs` | Endpoint behind the Apply button; runs the selected operation and returns the file. |
| `Controllers/HomeController.cs` | Serves the pages. |
| `Services/PdfService.cs` | PDF watermark and password. |
| `Services/WordService.cs` | Word watermark and password. |
| `Services/ExcelService.cs` | Excel watermark and password. |
| `Services/ImageWatermarkService.cs` | Image watermark with SkiaSharp. |
| `Services/ZipService.cs` | Creates ZIP files, optionally password-protected. |
| `Services/ConversionService.cs` | Word and PDF to image. |
| `Services/SampleFileFactory.cs` | Creates the built-in sample files. |
| `Models/` | Request model and the page catalog (titles, links, code snippets). |
| `Views/` | Razor layout and the shared page. |
| `wwwroot/` | `css/site.css`, `js/site.js` and `excel-watermark.png`. |

## Running the sample

1. Open a terminal in the project folder.
2. Restore and run:

   ```bash
   dotnet restore
   dotnet run --urls http://localhost:5100
   ```

3. Open <http://localhost:5100> in a browser.

## Syncfusion license

A license key is required, otherwise generated and converted files carry a trial notice. Provide it in one of these ways:

- Environment variable `SYNCFUSION_LICENSE_KEY`.
- `appsettings.json`:

  ```json
  "Syncfusion": { "LicenseKey": "<your key>" }
  ```

- Code: call `SyncfusionLicenseProvider.RegisterLicense("<your key>");` in `Program.cs` before any document is created.

`Program.cs` reads the environment variable first, then the `appsettings.json` value, and registers whichever it finds. A free community license is available at https://www.syncfusion.com/products/communitylicense.

## Sample files

- Sample PDF, Word, Excel, image, and ZIP content is created in code by `Services/SampleFileFactory.cs`, so no sample files are stored in the project.
- The Excel watermark is `wwwroot/excel-watermark.png`. Replace it to change the watermark.

