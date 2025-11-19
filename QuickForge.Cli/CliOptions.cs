using System.Collections.Generic;
using QuickForge.Core.Interfaces;

namespace QuickForge.Cli
{
    public class CliOptions
    {
        public string Action { get; set; } = string.Empty;
        public string Format { get; set; } = string.Empty;
        public string Quality { get; set; } = string.Empty; // low, medium, high
        public int Resize { get; set; } // percentage
        public List<string> Sources { get; set; } = new List<string>();
        public string BulkPattern { get; set; } = string.Empty; // A or D
        public string BaseName { get; set; } = string.Empty;
        public string Find { get; set; } = string.Empty;
        public string Replace { get; set; } = string.Empty;
        public bool Preview { get; set; }
        public string? OutputPath { get; set; } // Optional override
    }
}
