public class ThemeModel
{
    public string DisplayName { get; set; }
    public string Wallpaper { get; set; }   // relative path
    public string AccentColor { get; set; } // hex string
    public bool IsDarkMode { get; set; }
}