using System;
using System.IO;
using System.Linq;
using System.Windows;
using Microsoft.Win32;
using Microsoft.WindowsAPICodePack.Dialogs;
using DesktopTheme2JsonApp.Models;
using DesktopTheme2JsonApp.Services;

namespace DesktopTheme2JsonApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnBrowseTheme_Click(object sender, RoutedEventArgs e)
        {
            var openDialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Theme Files (*.theme;*.desktoptheme;*.deskthemepack)|*.theme;*.desktoptheme;*.deskthemepack"
            };

            if (openDialog.ShowDialog() == true)
            {
                TxtThemeFile.Text = openDialog.FileName;
            }
        }

        private void BtnBrowseFolder_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new CommonOpenFileDialog { IsFolderPicker = true };
            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                TxtOutputFolder.Text = dialog.FileName;
            }
        }

        private void BtnConvert_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TxtThemeFile.Text) || string.IsNullOrWhiteSpace(TxtOutputFolder.Text))
                {
                    System.Windows.MessageBox.Show("Please select both a theme file and an output folder.",
                        "Missing Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string selectedFile = TxtThemeFile.Text;
                string outputFolder = TxtOutputFolder.Text;

                string themeFile = selectedFile;
                string[] extraImages = null;

                // Handle .deskthemepack
                if (Path.GetExtension(selectedFile).Equals(".deskthemepack", StringComparison.OrdinalIgnoreCase))
                {
                    string tempFolder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
                    Directory.CreateDirectory(tempFolder);

                    var process = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = "expand",
                        Arguments = $"\"{selectedFile}\" -F:* \"{tempFolder}\"",
                        UseShellExecute = false,
                        CreateNoWindow = true
                    });
                    process.WaitForExit();

                    themeFile = Directory.GetFiles(tempFolder, "*.theme", SearchOption.AllDirectories).FirstOrDefault();
                    if (themeFile == null)
                    {
                        System.Windows.MessageBox.Show("No .theme file found inside .deskthemepack.",
                            "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    string backgroundDir = Path.Combine(tempFolder, "DesktopBackground");
                    if (Directory.Exists(backgroundDir))
                        extraImages = Directory.GetFiles(backgroundDir, "*.jpg", SearchOption.AllDirectories);
                }

                var parser = new ThemeParser(themeFile);
                var model = parser.ToModel();

                ThemeExporter.Export(model, outputFolder, themeFile, extraImages);

                System.Windows.MessageBox.Show("Theme exported successfully!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error: {ex.Message}", "Conversion Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}