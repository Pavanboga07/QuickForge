namespace QuickForge.Core.Interfaces
{
    public enum RenamePatternType
    {
        Sequence, // basename_01.jpg
        Replace   // find -> replace
    }

    public class RenameOptions
    {
        public RenamePatternType Type { get; set; }
        public string BaseName { get; set; } = string.Empty;
        public string Find { get; set; } = string.Empty;
        public string Replace { get; set; } = string.Empty;
    }

    public interface IFileRenamer
    {
        void Rename(string sourcePath, RenameOptions options, int index);
    }
}
