using System;
using System.IO;
using System.Linq;

namespace DmaCpcWatcherGui
{
    internal static class AppPaths
    {
        public static readonly string SharedRoot = ResolveSharedRoot();
        public static string DmaRoot => Path.Combine(SharedRoot, "DMA");

        public static void EnsureDirectories()
        {
            Directory.CreateDirectory(SharedRoot);
            Directory.CreateDirectory(DmaRoot);
        }

        private static string ResolveSharedRoot()
        {
            string configured = Environment.GetEnvironmentVariable("ESI_SUITE_ROOT");
            if (string.IsNullOrWhiteSpace(configured))
            {
                string sidecar = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "shared-root.txt");
                if (File.Exists(sidecar))
                    configured = File.ReadLines(sidecar)
                        .Select(line => line.Trim())
                        .FirstOrDefault(line => line.Length > 0 && !line.StartsWith("#"));
            }

            if (string.IsNullOrWhiteSpace(configured))
            {
                configured = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments),
                    "ESIControlSuite");
            }

            configured = Environment.ExpandEnvironmentVariables(configured.Trim().Trim('"'));
            if (!Path.IsPathRooted(configured))
                configured = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, configured);
            return Path.GetFullPath(configured);
        }
    }
}
