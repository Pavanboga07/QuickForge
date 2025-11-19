using System;
using System.IO;
using QuickForge.Core.Interfaces;

namespace QuickForge.Core.Services
{
    public class FileRenamer : IFileRenamer
    {
        private readonly ILogger _logger;

        public FileRenamer(ILogger logger)
        {
            _logger = logger;
        }

        public void Rename(string sourcePath, RenameOptions options, int index)
        {
            try
            {
                string directory = Path.GetDirectoryName(sourcePath) ?? string.Empty;
                string originalName = Path.GetFileNameWithoutExtension(sourcePath);
                string extension = Path.GetExtension(sourcePath);
                string newName = GenerateName(originalName, options, index);
                string newPath = Path.Combine(directory, $"{newName}{extension}");

                if (File.Exists(newPath))
                {
                    _logger.LogInfo($"Skipping rename for {sourcePath}: Target {newPath} already exists.");
                    return;
                }

                File.Move(sourcePath, newPath);
                _logger.LogInfo($"Renamed {sourcePath} to {newPath}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to rename {sourcePath}", ex);
                throw;
            }
        }

        private string GenerateName(string originalName, RenameOptions options, int index)
        {
            if (options.Type == RenamePatternType.Sequence)
            {
                // Pattern: basename_01
                return $"{options.BaseName}_{index:D2}";
            }
            else if (options.Type == RenamePatternType.Replace)
            {
                // Pattern: find -> replace
                if (string.IsNullOrEmpty(options.Find)) return originalName;
                return originalName.Replace(options.Find, options.Replace);
            }
            return originalName;
        }
    }
}
