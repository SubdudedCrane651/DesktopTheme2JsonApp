using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text.Json;
using DesktopTheme2JsonApp.Models;
using DesktopTheme2JsonApp.Services; // ✅ bring in ThemeIconExtractor

namespace DesktopTheme2JsonApp
{
    public static class ThemeExporter
    {
        public static void Export(
            ThemeModel model,
            string outputFolder,
            string themeFilePath,
            IEnumerable<string> extraImages = null)
        {
            string themeFolder = Path.Combine(outputFolder, model.DisplayName ?? "Theme");
            Directory.CreateDirectory(themeFolder);

            // Wallpapers
            string wallpapersDir = Path.Combine(themeFolder, "wallpapers");
            Directory.CreateDirectory(wallpapersDir);

            var resolvedWallpapers = new List<string>();
            foreach (var wp in model.Wallpapers)
            {
                string sourcePath = wp;
                if (!Path.IsPathRooted(sourcePath))
                {
                    string baseDir = Path.GetDirectoryName(themeFilePath);
                    sourcePath = Path.Combine(baseDir, sourcePath);
                }

                if (File.Exists(sourcePath))
                {
                    string destFile = Path.Combine(wallpapersDir, Path.GetFileName(sourcePath));
                    File.Copy(sourcePath, destFile, true);
                    resolvedWallpapers.Add(Path.Combine("wallpapers", Path.GetFileName(sourcePath)));
                }
            }

            if (extraImages != null)
            {
                foreach (var img in extraImages)
                {
                    if (File.Exists(img))
                    {
                        string destFile = Path.Combine(wallpapersDir, Path.GetFileName(img));
                        File.Copy(img, destFile, true);
                        resolvedWallpapers.Add(Path.Combine("wallpapers", Path.GetFileName(img)));
                    }
                }
            }

            model.Wallpapers = resolvedWallpapers;

            // ✅ Desktop Icons: scan the theme file’s directory for .ico files
            string iconsDir = Path.Combine(themeFolder, "icons");
            Directory.CreateDirectory(iconsDir);

            var resolvedIcons = new List<string>();
            string baseDirIcons = Path.GetDirectoryName(themeFilePath);

            foreach (var icoFile in Directory.GetFiles(baseDirIcons, "*.ico"))
            {
                string destFile = Path.Combine(iconsDir, Path.GetFileName(icoFile));
                File.Copy(icoFile, destFile, true);
                resolvedIcons.Add(Path.Combine("icons", Path.GetFileName(icoFile)));
            }

            model.Icons = resolvedIcons;

            // JSON
            string jsonPath = Path.Combine(themeFolder, "theme.json");
            File.WriteAllText(jsonPath, JsonSerializer.Serialize(model, new JsonSerializerOptions { WriteIndented = true }));

            // ZIP
            string zipPath = Path.Combine(outputFolder, $"{model.DisplayName}.zip");
            if (File.Exists(zipPath)) File.Delete(zipPath);
            ZipFile.CreateFromDirectory(themeFolder, zipPath);
        }
    }
}

