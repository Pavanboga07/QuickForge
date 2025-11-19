using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using QuickForge.Core.Interfaces;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;

namespace QuickForge.Core.Services
{
    public class PdfProcessor : IPdfProcessor
    {
        private readonly ILogger _logger;

        public PdfProcessor(ILogger logger)
        {
            _logger = logger;
        }

        public async Task MergeImagesToPdfAsync(IEnumerable<string> sourcePaths, string outputPath)
        {
            try
            {
                // PdfSharp 6.x requires explicit encoding provider registration
                System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

                using var outputDocument = new PdfDocument();

                foreach (var path in sourcePaths)
                {
                    string extension = Path.GetExtension(path).ToLower();
_logger.LogInfo($"Processing file: '{path}', Extension: '{extension}'");

                    if (extension == ".pdf")
                    {
                        // Import pages from existing PDF
                        try 
                        {
                            using var inputDocument = PdfReader.Open(path, PdfDocumentOpenMode.Import);
                            int count = inputDocument.PageCount;
                            for (int idx = 0; idx < count; idx++)
                            {
                                // Get the page from the external document...
                                PdfPage page = inputDocument.Pages[idx];
                                // ...and add it to the output document.
                                outputDocument.AddPage(page);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError($"Failed to import PDF: {path}", ex);
                            // Continue with other files? Or throw? Let's log and continue.
                        }
                    }
                    else
                    {
                        // Treat as Image
                        try
                        {
                            using var image = await Image.LoadAsync(path);
                            using var ms = new MemoryStream();
                            await image.SaveAsync(ms, new JpegEncoder { Quality = 90 });
                            ms.Position = 0;

                            var xImage = XImage.FromStream(ms);
                            var page = outputDocument.AddPage();
                            
                            page.Width = xImage.PixelWidth;
                            page.Height = xImage.PixelHeight;

                            using var gfx = XGraphics.FromPdfPage(page);
                            gfx.DrawImage(xImage, 0, 0, page.Width, page.Height);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError($"Failed to add image: {path}", ex);
                        }
                    }
                }

                outputDocument.Save(outputPath);
                _logger.LogInfo($"Merged to PDF: {outputPath}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to merge/save PDF", ex);
                throw;
            }
        }

        public async Task ConvertPdfToImagesAsync(string pdfPath, string outputDir)
        {
            try
            {
                // Use Windows.Data.Pdf (Native Windows API)
                var file = await Windows.Storage.StorageFile.GetFileFromPathAsync(Path.GetFullPath(pdfPath));
                var pdfDocument = await Windows.Data.Pdf.PdfDocument.LoadFromFileAsync(file);

                for (uint i = 0; i < pdfDocument.PageCount; i++)
                {
                    using var page = pdfDocument.GetPage(i);
                    string outputFilename = Path.Combine(outputDir, $"{Path.GetFileNameWithoutExtension(pdfPath)}_page{i + 1}.png");
                    
                    using var stream = new FileStream(outputFilename, FileMode.Create);
                    await page.RenderToStreamAsync(stream.AsRandomAccessStream());
                }
                _logger.LogInfo($"Converted PDF to images: {pdfPath}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to convert PDF to images", ex);
                throw;
            }
        }

        public async Task CompressPdfAsync(string pdfPath, string outputPath)
        {
            try
            {
                // Basic repacking using PdfSharp
                // This removes unused objects and can reduce size if the file was incrementally updated
                System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
                
                using var document = PdfReader.Open(pdfPath, PdfDocumentOpenMode.Import);
                using var outputDocument = new PdfDocument();
                
                // Set compression options
                outputDocument.Options.FlateEncodeMode = PdfFlateEncodeMode.BestCompression;
                outputDocument.Options.UseFlateDecoderForJpegImages = PdfUseFlateDecoderForJpegImages.Automatic;
                outputDocument.Options.CompressContentStreams = true;
                outputDocument.Options.NoCompression = false;

                foreach (var page in document.Pages)
                {
                    outputDocument.AddPage(page);
                }

                outputDocument.Save(outputPath);
                _logger.LogInfo($"Compressed PDF: {pdfPath} -> {outputPath}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to compress PDF", ex);
                throw;
            }
        }
    }
}
