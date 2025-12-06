using System.IO;
using System.IO.Compression;
using System.Text.Json;
using DesktopTheme2JsonApp.Models;

public static class ThemeExporter
{
    public static void Export(ThemeModel model, string outputFolder, string themeFilePath)
    {
        string themeFolder = Path.Combine(outputFolder, model.DisplayName);
        Directory.CreateDirectory(themeFolder);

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

        model.Wallpapers = resolvedWallpapers;

        string jsonPath = Path.Combine(themeFolder, "theme.json");
        File.WriteAllText(jsonPath, JsonSerializer.Serialize(model, new JsonSerializerOptions { WriteIndented = true }));

        string zipPath = Path.Combine(outputFolder, $"{model.DisplayName}.zip");
        if (File.Exists(zipPath)) File.Delete(zipPath);
        ZipFile.CreateFromDirectory(themeFolder, zipPath);
    }
}