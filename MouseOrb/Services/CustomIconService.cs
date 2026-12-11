using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Path = System.IO.Path;
using WpfPath = System.Windows.Shapes.Path;

namespace MouseOrb.Services
{
    public static class CustomIconService
    {
        private static readonly string IconsDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MouseOrb", "custom_icons");

        static CustomIconService()
        {
            try { Directory.CreateDirectory(IconsDir); } catch { }
        }

        public static string? ImportCustomIcon(string sourcePath)
        {
            try
            {
                if (!File.Exists(sourcePath)) return null;
                Directory.CreateDirectory(IconsDir);
                string ext = Path.GetExtension(sourcePath).ToLowerInvariant();
                string safeName = "custom_" + Guid.NewGuid().ToString("N")[..8] + ext;
                string dest = Path.Combine(IconsDir, safeName);
                File.Copy(sourcePath, dest, true);
                return safeName;
            }
            catch { return null; }
        }

        public static List<string> GetCustomIcons()
        {
            try
            {
                if (!Directory.Exists(IconsDir)) return new List<string>();
                return Directory.GetFiles(IconsDir)
                    .Select(Path.GetFileName)
                    .Where(f => !string.IsNullOrEmpty(f))
                    .ToList()!;
            }
            catch { return new List<string>(); }
        }

        public static bool DeleteCustomIcon(string iconKey)
        {
            try
            {
                string targetPath = Path.Combine(IconsDir, Path.GetFileName(iconKey));
                if (File.Exists(targetPath))
                {
                    File.Delete(targetPath);
                    return true;
                }
                return false;
            }
            catch { return false; }
        }

        public static bool TryCreateCustomVisual(string? iconKey, Brush brush, double size, out FrameworkElement? visual)
        {
            visual = null;
            if (string.IsNullOrWhiteSpace(iconKey)) return false;

            string targetPath = File.Exists(iconKey) ? iconKey : Path.Combine(IconsDir, iconKey);
            if (!File.Exists(targetPath)) return false;

            try
            {
                string ext = Path.GetExtension(targetPath).ToLowerInvariant();
                if (ext == ".svg")
                {
                    string content = File.ReadAllText(targetPath);
                    var match = Regex.Match(content, @"d\s*=\s*[""']([^""']+)[""']", RegexOptions.IgnoreCase);
                    if (match.Success)
                    {
                        var geom = Geometry.Parse(match.Groups[1].Value);
                        visual = new WpfPath
                        {
                            Data = geom, Stroke = brush, StrokeThickness = 1.8,
                            StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round,
                            StrokeLineJoin = PenLineJoin.Round, Fill = Brushes.Transparent,
                            Width = size, Height = size, Stretch = Stretch.Uniform,
                            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
                        };
                        return true;
                    }
                }

                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.UriSource = new Uri(targetPath, UriKind.Absolute);
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.DecodePixelWidth = Math.Max(32, (int)(size * 2));
                bmp.EndInit();
                bmp.Freeze();

                visual = new System.Windows.Controls.Image
                {
                    Source = bmp, Width = size, Height = size, Stretch = Stretch.Uniform,
                    HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
                };
                return true;
            }
            catch { return false; }
        }
    }
}
