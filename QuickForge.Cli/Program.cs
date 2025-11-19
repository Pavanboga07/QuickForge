using System;
using System.Threading.Tasks;
using QuickForge.Core.Interfaces;
using QuickForge.Core.Services;

namespace QuickForge.Cli
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Try to send to existing instance first
            if (await SingleInstanceService.TrySendToExistingInstance(args))
            {
                return; // Handled by another process
            }

            // If we are here, we are the server (first instance)
            await SingleInstanceService.RunServer(args, async (allArgsList) =>
            {
                ILogger logger = new FileLogger();
                IImageProcessor imageProcessor = new ImageProcessor(logger);
                IPdfProcessor pdfProcessor = new PdfProcessor(logger);
                IFileRenamer fileRenamer = new FileRenamer(logger);

                try
                {
                    // Aggregate sources from all args
                    // We assume the first set of args defines the Action/Options, 
                    // and subsequent args are just adding more sources (or identical args with different sources).
                    // For simplicity, we parse all of them and merge sources.
                    
                    var masterOptions = ArgParser.Parse(allArgsList[0]);
                    
                    for (int i = 1; i < allArgsList.Count; i++)
                    {
                        var otherOptions = ArgParser.Parse(allArgsList[i]);
                        // Merge sources
                        masterOptions.Sources.AddRange(otherOptions.Sources);
                    }

                    // Remove duplicates if any
                    masterOptions.Sources = new System.Collections.Generic.List<string>(new System.Collections.Generic.HashSet<string>(masterOptions.Sources));

                    if (string.IsNullOrEmpty(masterOptions.Action))
                    {
                        // Fallback or error
                        return;
                    }

                    switch (masterOptions.Action.ToLower())
                    {
                        case "convert":
                            await HandleConvert(masterOptions, imageProcessor, pdfProcessor);
                            break;
                        case "resize":
                            await HandleResize(masterOptions, imageProcessor);
                            break;
                        case "compress":
                            await HandleCompress(masterOptions, imageProcessor);
                            break;
                        case "merge":
                            await HandleMerge(masterOptions, pdfProcessor);
                            break;
                        case "rename":
                            HandleRename(masterOptions, fileRenamer);
                            break;
                        case "pdf-to-image":
                            await HandlePdfToImage(masterOptions, pdfProcessor);
                            break;
                        case "compress-pdf":
                            await HandleCompressPdf(masterOptions, pdfProcessor);
                            break;
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError("Fatal CLI error", ex);
                    Console.WriteLine($"Fatal Error: {ex}");
                }
            });
        }

        static async Task HandleConvert(CliOptions options, IImageProcessor processor, IPdfProcessor pdfProcessor)
        {
            if (!Enum.TryParse<ImageFormat>(options.Format, true, out var format))
            {
                Console.WriteLine($"Invalid format: {options.Format}");
                return;
            }

            if (format == ImageFormat.Pdf)
            {
                foreach (var source in options.Sources)
                {
                    Console.WriteLine($"Converting {source} to PDF...");
                    string directory = System.IO.Path.GetDirectoryName(source) ?? string.Empty;
                    string fileName = System.IO.Path.GetFileNameWithoutExtension(source);
                    string outputPath = System.IO.Path.Combine(directory, $"{fileName}_converted.pdf");
                    
                    await pdfProcessor.MergeImagesToPdfAsync(new[] { source }, outputPath);
                }
                return;
            }

            foreach (var source in options.Sources)
            {
                Console.WriteLine($"Converting {source}...");
                await processor.ConvertAsync(source, format);
            }
        }

        static async Task HandleResize(CliOptions options, IImageProcessor processor)
        {
            if (options.Resize <= 0)
            {
                Console.WriteLine("Invalid resize percentage.");
                return;
            }

            foreach (var source in options.Sources)
            {
                Console.WriteLine($"Resizing {source}...");
                await processor.ResizeAsync(source, options.Resize);
            }
        }

        static async Task HandleCompress(CliOptions options, IImageProcessor processor)
        {
            CompressionLevel level = options.Quality.ToLower() switch
            {
                "low" => CompressionLevel.Low,
                "high" => CompressionLevel.High,
                _ => CompressionLevel.Medium
            };

            foreach (var source in options.Sources)
            {
                Console.WriteLine($"Compressing {source}...");
                await processor.CompressAsync(source, level);
            }
        }

        static async Task HandleMerge(CliOptions options, IPdfProcessor processor)
        {
            string output = options.OutputPath ?? "images_merged.pdf";
            // If output is just a filename, combine with first source dir
            if (!System.IO.Path.IsPathRooted(output) && options.Sources.Count > 0)
            {
                string? dir = System.IO.Path.GetDirectoryName(options.Sources[0]);
                if (dir != null) output = System.IO.Path.Combine(dir, output);
            }

            Console.WriteLine($"Merging to {output}...");
            await processor.MergeImagesToPdfAsync(options.Sources, output);
        }

        static void HandleRename(CliOptions options, IFileRenamer renamer)
        {
            var renameOptions = new RenameOptions();
            
            if (options.BulkPattern == "A")
            {
                renameOptions.Type = RenamePatternType.Sequence;
                renameOptions.BaseName = options.BaseName;
            }
            else if (options.BulkPattern == "D")
            {
                renameOptions.Type = RenamePatternType.Replace;
                renameOptions.Find = options.Find;
                renameOptions.Replace = options.Replace;
            }
            else
            {
                Console.WriteLine("Invalid bulk pattern. Use A or D.");
                return;
            }

            int index = 1;
            foreach (var source in options.Sources)
            {
                Console.WriteLine($"Renaming {source}...");
                renamer.Rename(source, renameOptions, index++);
            }
        }
        static async Task HandlePdfToImage(CliOptions options, IPdfProcessor processor)
        {
            foreach (var source in options.Sources)
            {
                Console.WriteLine($"Converting PDF to Images: {source}...");
                string outputDir = System.IO.Path.GetDirectoryName(source) ?? string.Empty;
                await processor.ConvertPdfToImagesAsync(source, outputDir);
            }
        }

        static async Task HandleCompressPdf(CliOptions options, IPdfProcessor processor)
        {
            foreach (var source in options.Sources)
            {
                Console.WriteLine($"Compressing PDF: {source}...");
                string dir = System.IO.Path.GetDirectoryName(source) ?? string.Empty;
                string filename = System.IO.Path.GetFileNameWithoutExtension(source);
                string output = System.IO.Path.Combine(dir, $"{filename}_compressed.pdf");
                await processor.CompressPdfAsync(source, output);
            }
        }
    }
}
