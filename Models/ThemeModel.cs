using System.Collections.Generic;

namespace DesktopTheme2JsonApp.Models
{
    public class ThemeModel
    {
        public string DisplayName { get; set; }
        public List<string> Wallpapers { get; set; } = new();
        public string AccentColor { get; set; }
        public bool IsDarkMode { get; set; }
    }
}