using System;
using System.Collections.Generic;
using System.IO;   // <-- required for File.ReadAllLines
using DesktopTheme2JsonApp.Models;

namespace DesktopTheme2JsonApp
{
    public class ThemeParser
    {
        private readonly List<string> lines;

        public ThemeParser(string filePath)
        {
            lines = File.ReadAllLines(filePath).ToList();
        }

        public ThemeModel ToModel()
        {
            var model = new ThemeModel();

            foreach (var line in lines)
            {
                if (!line.Contains("=")) continue;
                var parts = line.Split('=', 2);
                var key = parts[0].Trim();
                var value = parts[1].Trim();

                switch (key)
                {
                    case "DisplayName":
                        model.DisplayName = value;
                        break;
                    case "ColorStyle":
                        model.AccentColor = value;
                        break;
                    case "ThemeMode":
                        model.IsDarkMode = value.Equals("Dark", StringComparison.OrdinalIgnoreCase);
                        break;
                    case "Wallpaper":
                        model.Wallpapers.Add(value);
                        break;
                    default:
                        if (key.StartsWith("Item", StringComparison.OrdinalIgnoreCase))
                            model.Wallpapers.Add(value);
                        break;
                }
            }

            return model;
        }
    }
}