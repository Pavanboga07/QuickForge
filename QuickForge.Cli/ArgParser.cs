using System;
using System.Collections.Generic;

namespace QuickForge.Cli
{
    public static class ArgParser
    {
        public static CliOptions Parse(string[] args)
        {
            var options = new CliOptions();
            for (int i = 0; i < args.Length; i++)
            {
                string arg = args[i].ToLower();
                string? next = (i + 1 < args.Length) ? args[i + 1] : null;

                switch (arg)
                {
                    case "--action":
                        options.Action = next ?? string.Empty;
                        i++;
                        break;
                    case "--format":
                        options.Format = next ?? string.Empty;
                        i++;
                        break;
                    case "--quality":
                        options.Quality = next ?? string.Empty;
                        i++;
                        break;
                    case "--resize":
                        if (int.TryParse(next, out int r)) options.Resize = r;
                        i++;
                        break;
                    case "--source":
                        if (!string.IsNullOrEmpty(next)) options.Sources.Add(next);
                        i++;
                        break;
                    case "--bulk-pattern":
                        options.BulkPattern = next ?? string.Empty;
                        i++;
                        break;
                    case "--base":
                        options.BaseName = next ?? string.Empty;
                        i++;
                        break;
                    case "--find":
                        options.Find = next ?? string.Empty;
                        i++;
                        break;
                    case "--replace":
                        options.Replace = next ?? string.Empty;
                        i++;
                        break;
                    case "--out":
                        options.OutputPath = next;
                        i++;
                        break;
                    case "--preview":
                        options.Preview = true;
                        break;
                }
            }
            return options;
        }
    }
}
