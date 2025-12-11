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

        private static readonly string[] IconKeys =
        {
            "IconResource", "RecycleBinIcon", "MyComputerIcon", "NetworkIcon"
        };

        public static List<string> ExtractIcons(string themeFilePath, string iconsDir)
        {
            var resolvedIcons = new List<string>();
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

                            if (resParts.Length == 2 && File.Exists(resParts[0]))
                            {
                                string dllPath = resParts[0];
                                int index = int.Parse(resParts[1]);

                                string destFile = Path.Combine(iconsDir, $"{Path.GetFileNameWithoutExtension(dllPath)}_{index}.ico");

                                IntPtr[] large = new IntPtr[1];
                                IntPtr[] small = new IntPtr[1];
                                int extracted = ExtractIconEx(dllPath, index, large, small, 1);

                                if (extracted > 0 && large[0] != IntPtr.Zero)
                                {
                                    using var icon = Icon.FromHandle(large[0]);
                                    using var fs = new FileStream(destFile, FileMode.Create);
                                    icon.Save(fs);
                                    resolvedIcons.Add(Path.Combine("icons", Path.GetFileName(destFile)));
                                }
                            }
                            else if (File.Exists(resource)) // plain .ico file
                            {
                                string destFile = Path.Combine(iconsDir, Path.GetFileName(resource));
                                File.Copy(resource, destFile, true);
                                resolvedIcons.Add(Path.Combine("icons", Path.GetFileName(resource)));
                            }
                        }
                    }
                }
            }

            return resolvedIcons;
        }
    }
}