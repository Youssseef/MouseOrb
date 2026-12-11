using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MouseOrb.Models;
using MouseOrb.Services;
using MouseOrb.UI;
using Xunit;
using IOPath = System.IO.Path;
using WpfPath = System.Windows.Shapes.Path;

namespace MouseOrb.Core.Tests
{
    public class IconServiceTests
    {
        private static void RunInSta(Action action)
        {
            Exception? ex = null;
            var thread = new Thread(() =>
            {
                try { action(); }
                catch (Exception e) { ex = e; }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
            if (ex != null) throw ex;
        }

        [Fact]
        public void VectorIcons_ResolvesKeyAndReturnsPath()
        {
            RunInSta(() =>
            {
                var brush = new SolidColorBrush(Colors.White);
                var element = VectorIcons.CreateVectorPath("terminal", brush, 24);

                Assert.NotNull(element);
                Assert.IsType<WpfPath>(element);
                var path = (WpfPath)element;
                Assert.NotNull(path.Data);
            });
        }

        [Fact]
        public void VectorIcons_AllPresetIconsResolveToGeometry()
        {
            RunInSta(() =>
            {
                var brush = new SolidColorBrush(Colors.Cyan);
                foreach (var (key, label) in SystemActionPresets.PresetIcons)
                {
                    var visual = VectorIcons.CreateVectorPath(key, brush, 20);
                    Assert.NotNull(visual);
                    Assert.IsType<WpfPath>(visual);
                    var path = (WpfPath)visual;
                    Assert.NotNull(path.Data);
                }
            });
        }

        [Theory]
        [InlineData("Visual Studio", "VS")]
        [InlineData("Google Chrome", "GC")]
        [InlineData("Task Manager", "TM")]
        [InlineData("Chrome", "CH")]
        [InlineData("Cut", "CU")]
        [InlineData("A", "A")]
        [InlineData("", "MO")]
        [InlineData(null, "MO")]
        public void VectorIcons_ExtractInitials_ReturnsAccurateInitials(string? input, string expected)
        {
            var initials = VectorIcons.ExtractInitials(input);
            Assert.Equal(expected, initials);
        }

        [Fact]
        public void VectorIcons_CreateItemVisual_DynamicMonogramFallback()
        {
            RunInSta(() =>
            {
                var itemNoIcon = new OrbMenuItem { Label = "Visual Studio", Icon = "", IconType = IconType.TwoChar };
                var visual = VectorIcons.CreateItemVisual(itemNoIcon, Brushes.Cyan, 20);
                Assert.NotNull(visual);
                Assert.IsType<Border>(visual);
                var border = (Border)visual;
                Assert.IsType<TextBlock>(border.Child);
                var tb = (TextBlock)border.Child;
                Assert.Equal("VS", tb.Text);
            });
        }

        [Fact]
        public void VectorIcons_FallbackReturnsValidPathForUnknownKey()
        {
            RunInSta(() =>
            {
                var visual = VectorIcons.CreateVectorPath("unknown_key_xyz", Brushes.White, 20);
                Assert.NotNull(visual);
                Assert.IsType<WpfPath>(visual);
                var path = (WpfPath)visual;
                Assert.NotNull(path.Data);
            });
        }

        [Fact]
        public void PresetIcons_ContainsAllEssentialCategories()
        {
            var presets = SystemActionPresets.PresetIcons.Select(p => p.key).ToList();
            Assert.NotEmpty(presets);
            Assert.True(presets.Count >= 50);

            Assert.Contains("terminal", presets);
            Assert.Contains("code", presets);
            Assert.Contains("git_branch", presets);
            Assert.Contains("gamepad", presets);
            Assert.Contains("palette", presets);
            Assert.Contains("wifi", presets);
            Assert.Contains("bluetooth", presets);
            Assert.Contains("battery", presets);
            Assert.Contains("database", presets);
        }

        [Fact]
        public void CustomIconService_DirectoryCanBeEnumerated()
        {
            var icons = CustomIconService.GetCustomIcons();
            Assert.NotNull(icons);
        }

        [Fact]
        public void CustomIconService_ImportAndRetrieveIcon()
        {
            RunInSta(() =>
            {
                var testSvg = "<svg viewBox=\"0 0 24 24\"><path d=\"M12 2L2 22h20L12 2z\"/></svg>";
                var tempFile = IOPath.Combine(IOPath.GetTempPath(), $"test_icon_{Guid.NewGuid():N}.svg");
                File.WriteAllText(tempFile, testSvg);

                string? iconKey = null;
                try
                {
                    iconKey = CustomIconService.ImportCustomIcon(tempFile);
                    Assert.NotNull(iconKey);

                    var icons = CustomIconService.GetCustomIcons();
                    Assert.Contains(iconKey, icons);

                    bool ok = CustomIconService.TryCreateCustomVisual(iconKey, new SolidColorBrush(Colors.Cyan), 20, out FrameworkElement? visual);
                    Assert.True(ok);
                    Assert.NotNull(visual);
                }
                finally
                {
                    if (File.Exists(tempFile))
                    {
                        File.Delete(tempFile);
                    }
                    if (!string.IsNullOrEmpty(iconKey))
                    {
                        CustomIconService.DeleteCustomIcon(iconKey);
                    }
                }
            });
        }
    }
}
