# PhotoToPdf

A simple .NET 10 console application that converts images from a folder into a single PDF document using QuestPDF.

## Supported Image Formats

- JPG/JPEG
- PNG
- BMP
- WebP
- GIF
- TIFF/TIF

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- QuestPDF (automatically restored via NuGet)

## Usage

### Build

```bash
dotnet build
```

### Run

```bash
dotnet run
```

The application will prompt you to enter the folder path containing images. It will:

1. Scan the folder for supported image files
2. Sort them alphabetically
3. Generate a multi-page PDF (`ConvertedPhotos.pdf`) with each image on its own page
4. Save the PDF in the same folder

## Output

The generated PDF will be named `ConvertedPhotos.pdf` and saved in the source folder you provide.

## Configuration

- Page size: A4
- Margins: None (images fill the entire page)
- Image handling: Centered and scaled while maintaining aspect ratio

## License

This project uses QuestPDF under the Community License. See [QuestPDF Licensing](https://www.questpdf.com/license/) for details.
