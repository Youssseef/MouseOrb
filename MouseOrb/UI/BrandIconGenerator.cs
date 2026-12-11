using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using DrawingIcon = System.Drawing.Icon;
using Path = System.Windows.Shapes.Path;
using Size = System.Windows.Size;
using Rectangle = System.Windows.Shapes.Rectangle;

namespace MouseOrb.UI
{
    public static class BrandIconGenerator
    {
        private static DrawingIcon? _cachedBrandIcon;
        private static readonly object _sync = new();

        public static DrawingIcon CreateBrandIcon()
        {
            if (_cachedBrandIcon != null) return _cachedBrandIcon;
            lock (_sync)
            {
                if (_cachedBrandIcon != null) return _cachedBrandIcon;
                _cachedBrandIcon = GenerateBrandIcon();
                return _cachedBrandIcon;
            }
        }

        public static void SaveBrandIconToDisk(string icoPath)
        {
            try
            {
                using var icon = GenerateBrandIcon();
                using var fs = new FileStream(icoPath, FileMode.Create, FileAccess.Write);
                icon.Save(fs);
            }
            catch { }
        }

        private static DrawingIcon GenerateBrandIcon()
        {
            int[] sizes = new[] { 16, 24, 32, 48, 64, 128, 256 };
            var pngStreams = new List<byte[]>();

            foreach (var size in sizes)
            {
                var rootVb = new Viewbox
                {
                    Width = size, Height = size, Stretch = Stretch.Uniform,
                    HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
                };

                var masterCanvas = new Canvas { Width = 613, Height = 617 };

                var bg = new Rectangle
                {
                    Width = 612.5, Height = 617, RadiusX = 306.25, RadiusY = 306.25,
                    Fill = new SolidColorBrush(Color.FromRgb(8, 13, 26))
                };
                masterCanvas.Children.Add(bg);

                var rim = new Rectangle
                {
                    Width = 612.5, Height = 617, RadiusX = 306.25, RadiusY = 306.25,
                    Fill = Brushes.Transparent,
                    Stroke = new SolidColorBrush(Color.FromArgb(50, 34, 211, 238)), StrokeThickness = 6
                };
                masterCanvas.Children.Add(rim);

                var emblemCanvas = new Canvas { Width = 453, Height = 457 };
                Canvas.SetLeft(emblemCanvas, 80);
                Canvas.SetTop(emblemCanvas, 80);

                emblemCanvas.Children.Add(new Path { Data = MouseOrbBrand.VioletGeom, Fill = MouseOrbBrand.VioletBrush });
                emblemCanvas.Children.Add(new Path { Data = MouseOrbBrand.CyanRailGeom, Fill = MouseOrbBrand.CyanBrush });
                emblemCanvas.Children.Add(new Path { Data = MouseOrbBrand.CyanDotGeom, Fill = MouseOrbBrand.CyanBrush });
                emblemCanvas.Children.Add(new Path { Data = MouseOrbBrand.WhiteRibbonGeom, Fill = MouseOrbBrand.WhiteBrush });

                masterCanvas.Children.Add(emblemCanvas);
                rootVb.Child = masterCanvas;

                rootVb.Measure(new Size(size, size));
                rootVb.Arrange(new Rect(0, 0, size, size));
                rootVb.UpdateLayout();

                var rtb = new RenderTargetBitmap(size, size, 96, 96, PixelFormats.Pbgra32);
                rtb.Render(rootVb);

                var encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(rtb));
                using var ms = new MemoryStream();
                encoder.Save(ms);
                pngStreams.Add(ms.ToArray());
            }

            using var icoMs = new MemoryStream();
            using var bw = new BinaryWriter(icoMs);

            bw.Write((ushort)0);
            bw.Write((ushort)1);
            bw.Write((ushort)sizes.Length);

            uint offset = (uint)(6 + (sizes.Length * 16));
            for (int i = 0; i < sizes.Length; i++)
            {
                byte s = (byte)(sizes[i] >= 256 ? 0 : sizes[i]);
                byte[] pngData = pngStreams[i];
                bw.Write(s); bw.Write(s); bw.Write((byte)0); bw.Write((byte)0);
                bw.Write((ushort)1); bw.Write((ushort)32);
                bw.Write((uint)pngData.Length);
                bw.Write(offset);
                offset += (uint)pngData.Length;
            }

            for (int i = 0; i < sizes.Length; i++)
                bw.Write(pngStreams[i]);

            bw.Flush();
            icoMs.Position = 0;
            return new DrawingIcon(icoMs);
        }
    }
}
