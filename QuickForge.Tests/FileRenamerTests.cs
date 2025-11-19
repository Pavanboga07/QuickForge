using System;
using System.IO;
using Moq;
using QuickForge.Core.Interfaces;
using QuickForge.Core.Services;
using Xunit;

namespace QuickForge.Tests
{
    public class FileRenamerTests : IDisposable
    {
        private readonly string _testDir;
        private readonly Mock<ILogger> _mockLogger;
        private readonly FileRenamer _renamer;

        public FileRenamerTests()
        {
            _testDir = Path.Combine(Path.GetTempPath(), "QuickForgeTests_Rename_" + Guid.NewGuid());
            Directory.CreateDirectory(_testDir);
            _mockLogger = new Mock<ILogger>();
            _renamer = new FileRenamer(_mockLogger.Object);
        }

        public void Dispose()
        {
            if (Directory.Exists(_testDir))
            {
                try { Directory.Delete(_testDir, true); } catch { }
            }
        }

        [Fact]
        public void Rename_Sequence_ShouldRenameCorrectly()
        {
            string source = Path.Combine(_testDir, "original.txt");
            File.WriteAllText(source, "content");

            var options = new RenameOptions
            {
                Type = RenamePatternType.Sequence,
                BaseName = "file"
            };

            _renamer.Rename(source, options, 1);

            string expected = Path.Combine(_testDir, "file_01.txt");
            Assert.True(File.Exists(expected));
            Assert.False(File.Exists(source));
        }

        [Fact]
        public void Rename_Replace_ShouldRenameCorrectly()
        {
            string source = Path.Combine(_testDir, "vacation_2023.txt");
            File.WriteAllText(source, "content");

            var options = new RenameOptions
            {
                Type = RenamePatternType.Replace,
                Find = "vacation",
                Replace = "holiday"
            };

            _renamer.Rename(source, options, 0);

            string expected = Path.Combine(_testDir, "holiday_2023.txt");
            Assert.True(File.Exists(expected));
        }
    }
}
