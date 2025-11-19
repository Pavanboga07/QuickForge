using System;
using System.IO;
using System.Threading.Tasks;
using QuickForge.Core.Interfaces;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;

namespace QuickForge.Core.Services
{
    public class ImageProcessor : IImageProcessor
    {
        private readonly ILogger _logger;

        public ImageProcessor(ILogger logger)
        {
            _logger = logger;
        }

        public async Task ConvertAsync(string sourcePath, ImageFormat targetFormat)
        {
            try
            {
                using var image = await Image.LoadAsync(sourcePath);
                string directory = Path.GetDirectoryName(sourcePath) ?? string.Empty;
                string fileName = Path.GetFileNameWithoutExtension(sourcePath);
                string extension = targetFormat.ToString().ToLower();
                string outputPath = Path.Combine(directory, $"{fileName}_converted.{extension}");

                IImageEncoder encoder = targetFormat switch
                {
                    ImageFormat.Jpg => new JpegEncoder(),
                    ImageFormat.Png => new PngEncoder(),
                    ImageFormat.Webp => new WebpEncoder(),
                    _ => throw new NotSupportedException($"Format {targetFormat} not supported for conversion target.")
                };

                await image.SaveAsync(outputPath, encoder);
                _logger.LogInfo($"Converted {sourcePath} to {outputPath}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to convert {sourcePath}", ex);
                throw;
            }
        }

        public async Task ResizeAsync(string sourcePath, int scalePercentage)
        {
            try
            {
                using var image = await Image.LoadAsync(sourcePath);
                int newWidth = (int)(image.Width * (scalePercentage / 100.0));
                int newHeight = (int)(image.Height * (scalePercentage / 100.0));

                image.Mutate(x => x.Resize(newWidth, newHeight));

                string directory = Path.GetDirectoryName(sourcePath) ?? string.Empty;
                string fileName = Path.GetFileNameWithoutExtension(sourcePath);
                string extension = Path.GetExtension(sourcePath);
                string outputPath = Path.Combine(directory, $"{fileName}_resized{extension}");

                await image.SaveAsync(outputPath);
                _logger.LogInfo($"Resized {sourcePath} to {outputPath} ({scalePercentage}%)");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to resize {sourcePath}", ex);
                throw;
            }
        }

        public async Task CompressAsync(string sourcePath, CompressionLevel level)
        {
            try
            {
                using var image = await Image.LoadAsync(sourcePath);
                
                int quality = level switch
                {
                    CompressionLevel.Low => 95,
                    CompressionLevel.Medium => 80,
                    CompressionLevel.High => 60,
                    _ => 80
                };

                // Determine encoder based on file extension or default to Jpeg if unknown/generic
                // Note: Compression usually applies to lossy formats like JPG/WebP. 
                // PNG compression is different (lossless), but we can adjust compression level.
                // For simplicity and "Quick Actions" nature, we will focus on Quality for Jpeg/WebP.
                
                IImageEncoder encoder;
                string extension = Path.GetExtension(sourcePath).ToLower();

                if (extension == ".png")
                {
                    // PNG doesn't have "Quality" in the same way, but has compression level.
                    // Mapping loosely: Low compression (fast) vs High compression (slow, smaller)
                    // But user request says "Quality". For PNG, we might just pass through or use default.
                    // Let's use PngEncoder with default settings for now to avoid complexity, 
                    // or map levels to PngCompressionLevel if needed.
                    encoder = new PngEncoder(); 
                }
                else if (extension == ".webp")
                {
                    encoder = new WebpEncoder { Quality = quality };
                }
                else
                {
                    // Default to Jpeg
                    encoder = new JpegEncoder { Quality = quality };
                }

                string directory = Path.GetDirectoryName(sourcePath) ?? string.Empty;
                string fileName = Path.GetFileNameWithoutExtension(sourcePath);
                string outExtension = extension; 
                string outputPath = Path.Combine(directory, $"{fileName}_compressed{outExtension}");

                await image.SaveAsync(outputPath, encoder);
                _logger.LogInfo($"Compressed {sourcePath} to {outputPath} (Quality: {quality})");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to compress {sourcePath}", ex);
                throw;
            }
        }
    }
}
