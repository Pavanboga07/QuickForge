using System.Collections.Generic;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QuickForge.Core.Interfaces
{
    public interface IPdfProcessor
    {
        // Merges multiple images or PDFs into a single PDF
        Task MergeImagesToPdfAsync(IEnumerable<string> sourcePaths, string outputPath);
        
        // Converts PDF pages to images
        Task ConvertPdfToImagesAsync(string pdfPath, string outputDir);
        
        // Compresses/Repacks PDF
        Task CompressPdfAsync(string pdfPath, string outputPath);
    }
}
