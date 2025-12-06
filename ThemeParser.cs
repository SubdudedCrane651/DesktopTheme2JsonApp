using System.IO;
using System.Collections.Generic;

public class ThemeParser
{
    private readonly Dictionary<string, string> values = new();

    public ThemeParser(string filePath)
    {
        foreach (var line in File.ReadAllLines(filePath))
        {
            if (line.Contains("="))
            {
                var parts = line.Split('=', 2);
                values[parts[0].Trim()] = parts[1].Trim();
            }
        }
    }

    public ThemeModel ToModel()
    {
        return new ThemeModel
        {
            DisplayName = values.TryGetValue("DisplayName", out var name) ? name : "Untitled",
            Wallpaper = values.TryGetValue("Wallpaper", out var wp) ? wp : null,
            AccentColor = values.TryGetValue("ColorStyle", out var color) ? color : "#0078D7",
            IsDarkMode = values.TryGetValue("ThemeMode", out var mode) && mode.Equals("Dark", StringComparison.OrdinalIgnoreCase)
        };
    }
}