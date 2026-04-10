using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

// QuestPDF requires setting the License
QuestPDF.Settings.License = LicenseType.Community;

// 1. Read folder path from console
Console.Write("Enter folder path containing images: ");
string? folderPath = Console.ReadLine();

if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
{
    Console.WriteLine("Invalid folder path.");
    return;
}

string outputPdf = Path.Combine(folderPath, "ConvertedPhotos.pdf");
string[] extensions = { "*.jpg", "*.jpeg", "*.png", "*.bmp", "*.webp", "*.gif", "*.tiff", "*.tif" };

// 2. Get all images
var imageFiles = extensions
    .SelectMany(ext => Directory.GetFiles(folderPath, ext))
    .OrderBy(f => f) // Sort by name
    .ToList();

if (!imageFiles.Any())
{
    Console.WriteLine("No images found in the directory.");
    return;
}

Console.WriteLine($"Found {imageFiles.Count} image(s). Converting to PDF...");

// 3. Generate PDF
Document.Create(container =>
{
    foreach (var imgPath in imageFiles)
    {
        container.Page(page =>
        {
            page.Margin(0);
            page.Size(PageSizes.A4);

            // This ensures the image fills the page while maintaining aspect ratio
            page.Content().AlignCenter().AlignMiddle().Image(imgPath);
        });
    }
})
.GeneratePdf(outputPdf);

Console.WriteLine($"Success! PDF created: {outputPdf}");