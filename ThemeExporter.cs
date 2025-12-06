using System.IO;
using System.IO.Compression;
using System.Text.Json;

public static class ThemeExporter
{
    public static void Export(ThemeModel model, string outputFolder)
    {
        string themeFolder = Path.Combine(outputFolder, model.DisplayName);
        Directory.CreateDirectory(themeFolder);

        // Copy wallpaper
        string wallpapersDir = Path.Combine(themeFolder, "wallpapers");
        Directory.CreateDirectory(wallpapersDir);

        string wallpaperFile = null;
        if (!string.IsNullOrEmpty(model.Wallpaper) && File.Exists(model.Wallpaper))
        {
            wallpaperFile = Path.Combine("wallpapers", Path.GetFileName(model.Wallpaper));
            File.Copy(model.Wallpaper, Path.Combine(themeFolder, wallpaperFile), true);
            model.Wallpaper = wallpaperFile; // relative path
        }

        // Serialize JSON
        string jsonPath = Path.Combine(themeFolder, "theme.json");
        File.WriteAllText(jsonPath, JsonSerializer.Serialize(model, new JsonSerializerOptions { WriteIndented = true }));

        // Zip everything
        string zipPath = Path.Combine(outputFolder, $"{model.DisplayName}.zip");
        if (File.Exists(zipPath)) File.Delete(zipPath);
        ZipFile.CreateFromDirectory(themeFolder, zipPath);
    }
}