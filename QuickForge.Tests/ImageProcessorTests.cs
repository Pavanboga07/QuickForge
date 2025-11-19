using System;
using System.IO;
using System.Threading.Tasks;
using Moq;
using QuickForge.Core.Interfaces;
using QuickForge.Core.Services;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using Xunit;

namespace QuickForge.Tests
{
    public class ImageProcessorTests : IDisposable
    {
        private readonly string _testDir;
        private readonly Mock<ILogger> _mockLogger;
        private readonly ImageProcessor _processor;

        public ImageProcessorTests()
        {
            _testDir = Path.Combine(Path.GetTempPath(), "QuickForgeTests_" + Guid.NewGuid());
            Directory.CreateDirectory(_testDir);
            _mockLogger = new Mock<ILogger>();
            _processor = new ImageProcessor(_mockLogger.Object);
        }

        public void Dispose()
        {
            if (Directory.Exists(_testDir))
            {
                try { Directory.Delete(_testDir, true); } catch { }
            }
        }

        private string CreateTestImage(string name, int width = 100, int height = 100)
        {
            string path = Path.Combine(_testDir, name);
            using (var image = new Image<Rgba32>(width, height))
            {
                image.SaveAsPng(path);
            }
            return path;
        }

        [Fact]
        public async Task ConvertAsync_ShouldConvertPngToJpg()
        {
            string source = CreateTestImage("test.png");
            await _processor.ConvertAsync(source, ImageFormat.Jpg);

            string expected = Path.Combine(_testDir, "test_converted.jpg");
            Assert.True(File.Exists(expected));
        }

        [Fact]
        public async Task ResizeAsync_ShouldResizeImage()
        {
            string source = CreateTestImage("resize_test.png", 100, 100);
            await _processor.ResizeAsync(source, 50);

            string expected = Path.Combine(_testDir, "resize_test_resized.png");
            Assert.True(File.Exists(expected));

            using var info = await Image.LoadAsync(expected);
            Assert.Equal(50, info.Width);
            Assert.Equal(50, info.Height);
        }

        [Fact]
        public async Task CompressAsync_ShouldCreateCompressedFile()
        {
            string source = CreateTestImage("compress_test.jpg"); // SaveAsPng in helper, but let's rename for test logic if needed or just use png
            // Re-save as jpg for compression test to be meaningful
            using (var img = new Image<Rgba32>(100, 100)) img.SaveAsJpeg(source);

            await _processor.CompressAsync(source, CompressionLevel.Medium);

            string expected = Path.Combine(_testDir, "compress_test_compressed.jpg");
            Assert.True(File.Exists(expected));
        }
    }
}
