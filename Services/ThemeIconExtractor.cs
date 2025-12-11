using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Drawing;

namespace DesktopTheme2JsonApp.Services
{
    public static class ThemeIconExtractor
    {
        [DllImport("Shell32.dll", CharSet = CharSet.Auto)]
        private extern static int ExtractIconEx(string lpszFile, int nIconIndex,
            IntPtr[] phiconLarge, IntPtr[] phiconSmall, int nIcons);

        // Keys we care about in .theme files
        private static readonly string[] IconKeys =
        {
            "IconResource", "RecycleBinIcon", "MyComputerIcon", "NetworkIcon"
        };

        public static Dictionary<string, string> ExtractIcons(string themeFilePath, string iconsDir)
        {
            var resolvedIcons = new Dictionary<string, string>();
            Directory.CreateDirectory(iconsDir);

            foreach (var line in File.ReadAllLines(themeFilePath))
            {
                foreach (var key in IconKeys)
                {
                    if (line.StartsWith(key, StringComparison.OrdinalIgnoreCase))
                    {
                        var parts = line.Split('=');
                        if (parts.Length == 2)
                        {
                            string resource = parts[1].Trim();
                            var resParts = resource.Split(',');

                            string destFile = null;

                            if (resParts.Length == 2 && File.Exists(resParts[0]))
                            {
                                string dllPath = resParts[0];
                                int index = int.Parse(resParts[1]);

                                destFile = Path.Combine(iconsDir, $"{Path.GetFileNameWithoutExtension(dllPath)}_{index}.ico");

                                IntPtr[] large = new IntPtr[1];
                                IntPtr[] small = new IntPtr[1];
                                int extracted = ExtractIconEx(dllPath, index, large, small, 1);

                                if (extracted > 0 && large[0] != IntPtr.Zero)
                                {
                                    using var icon = Icon.FromHandle(large[0]);
                                    using var fs = new FileStream(destFile, FileMode.Create);
                                    icon.Save(fs);
                                }
                            }
                            else if (File.Exists(resource)) // plain .ico file
                            {
                                destFile = Path.Combine(iconsDir, Path.GetFileName(resource));
                                File.Copy(resource, destFile, true);
                            }

                            if (destFile != null)
                            {
                                // ✅ store mapping: key -> relative path
                                resolvedIcons[key] = Path.Combine("icons", Path.GetFileName(destFile));
                            }
                        }
                    }
                }
            }

            // Fallback: copy any .ico files in theme directory if no keys matched
            if (resolvedIcons.Count == 0)
            {
                string baseDir = Path.GetDirectoryName(themeFilePath);
                foreach (var icoFile in Directory.GetFiles(baseDir, "*.ico"))
                {
                    string destFile = Path.Combine(iconsDir, Path.GetFileName(icoFile));
                    File.Copy(icoFile, destFile, true);
                    resolvedIcons[Path.GetFileNameWithoutExtension(icoFile)] = Path.Combine("icons", Path.GetFileName(icoFile));
                }
            }

            return resolvedIcons;
        }
    }
}