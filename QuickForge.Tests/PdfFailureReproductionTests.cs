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
    public class PdfFailureReproductionTests : IDisposable
    {
        private readonly string _testDir;
        private readonly Mock<ILogger> _mockLogger;
        private readonly PdfProcessor _processor;

        public PdfFailureReproductionTests()
        {
            _testDir = Path.Combine(Path.GetTempPath(), "QuickForgePdfRepro_" + Guid.NewGuid());
            Directory.CreateDirectory(_testDir);
            _mockLogger = new Mock<ILogger>();
            _processor = new PdfProcessor(_mockLogger.Object);
        }

        public void Dispose()
        {
            if (Directory.Exists(_testDir))
            {
                try { Directory.Delete(_testDir, true); } catch { }
            }
        }

        private string CreateTestImage(string name)
        {
            string path = Path.Combine(_testDir, name);
            using (var image = new Image<Rgba32>(100, 100))
            {
                image.SaveAsPng(path);
            }
            return path;
        }

        [Fact]
        public async Task MergeImagesToPdfAsync_ShouldNotThrow()
        {
            string img1 = CreateTestImage("img1.png");
            string img2 = CreateTestImage("img2.png");
            string output = Path.Combine(_testDir, "output.pdf");

            try 
            {
                await _processor.MergeImagesToPdfAsync(new[] { img1, img2 }, output);
            }
            catch (Exception ex)
            {
                // Log the exception to console so we can see it in test output
                Console.WriteLine($"Test Failed with: {ex}");
                throw;
            }

            Assert.True(File.Exists(output), "PDF file was not created");
            Assert.True(new FileInfo(output).Length > 0, "PDF file is empty");
        }
    }
}
