using System.Threading.Tasks;

namespace QuickForge.Core.Interfaces
{
    public enum ImageFormat
    {
        Jpg,
        Png,
        Webp,
        Pdf
    }

    public enum CompressionLevel
    {
        Low,    // 95
        Medium, // 80
        High    // 60
    }

    public interface IImageProcessor
    {
        Task ConvertAsync(string sourcePath, ImageFormat targetFormat);
        Task ResizeAsync(string sourcePath, int scalePercentage);
        Task CompressAsync(string sourcePath, CompressionLevel level);
    }
}
