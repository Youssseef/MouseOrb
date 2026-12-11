using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MouseOrb.Models;
using MouseOrb.Services;
using MouseOrb.UI;

namespace MouseOrb.Settings.Controllers
{
    public static class InspectorPickers
    {
        public static void BuildIconGrid(StackPanel panel, OrbMenuItem item, Action onChanged, Action onRebuild)
        {
            var headerGrid = new Grid { Margin = new Thickness(0, 4, 0, 4) };
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            headerGrid.Children.Add(new TextBlock
            {
                Text = LocalizationService.Get("IconLibrary"), FontSize = 10, FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromArgb(200, 226, 232, 240)), VerticalAlignment = VerticalAlignment.Center
            });

            var importBtn = new Button
            {
                Content = LocalizationService.Get("ImportFile"), FontSize = 9.5, FontWeight = FontWeights.SemiBold,
                Style = (Style)panel.FindResource("VisionPillBtn"), Padding = new Thickness(7, 2, 7, 2),
                Cursor = Cursors.Hand, ToolTip = Services.LocalizationService.Get("ImportCustomIconTooltip")
            };
            importBtn.Click += (_, _) =>
            {
                var dlg = new Microsoft.Win32.OpenFileDialog
                {
                    Filter = "Icons & Images (*.svg;*.png;*.ico;*.jpg)|*.svg;*.png;*.ico;*.jpg|All Files (*.*)|*.*",
                    Title = Services.LocalizationService.Get("SelectCustomIcon")
                };
                if (dlg.ShowDialog() == true)
                {
                    var imported = Services.CustomIconService.ImportCustomIcon(dlg.FileName);
                    if (imported != null)
                    {
                        item.IconType = IconType.Vector;
                        item.Icon = imported;
                        onChanged();
                        onRebuild();
                    }
                }
            };
            Grid.SetColumn(importBtn, 1);
            headerGrid.Children.Add(importBtn);
            panel.Children.Add(headerGrid);

            var scrollBox = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(14, 255, 255, 255)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(25, 255, 255, 255)),
                BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8),
                Padding = new Thickness(4), MaxHeight = 115, Margin = new Thickness(0, 2, 0, 8)
            };

            var scroller = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
            var grid = new WrapPanel();

            bool isMonogramCurrent = item.IconType == IconType.TwoChar || string.IsNullOrWhiteSpace(item.Icon);
            string initials = VectorIcons.ExtractInitials(item.Label);

            var monoBtn = new Button
            {
                Width = 28, Height = 28, Margin = new Thickness(0, 0, 3, 3),
                Background = isMonogramCurrent ? new SolidColorBrush(Color.FromArgb(50, 34, 211, 238)) : new SolidColorBrush(Color.FromArgb(16, 255, 255, 255)),
                BorderThickness = new Thickness(isMonogramCurrent ? 1.5 : 1),
                BorderBrush = isMonogramCurrent ? new SolidColorBrush(Color.FromRgb(34, 211, 238)) : new SolidColorBrush(Color.FromArgb(30, 255, 255, 255)),
                Cursor = Cursors.Hand, ToolTip = $"Initials Monogram [{initials}] (First two letters of '{item.Label}')", Style = (Style)panel.FindResource("VisionWinBtn")
            };
            monoBtn.Content = new TextBlock
            {
                Text = initials, FontSize = 9.5, FontWeight = FontWeights.Bold,
                Foreground = isMonogramCurrent ? new SolidColorBrush(Color.FromRgb(34, 211, 238)) : Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
            };
            monoBtn.Click += (_, _) =>
            {
                Services.AudioFeedbackService.PlayTick();
                item.IconType = IconType.TwoChar;
                item.Icon = "";
                onChanged();
                onRebuild();
            };
            grid.Children.Add(monoBtn);

            void AddIconButton(string key, string label, bool isCustom = false)
            {
                bool isCurrent = !isMonogramCurrent && string.Equals(item.Icon, key, StringComparison.OrdinalIgnoreCase);
                var btn = new Button
                {
                    Width = 28, Height = 28, Margin = new Thickness(0, 0, 3, 3),
                    Background = isCurrent ? new SolidColorBrush(Color.FromArgb(50, 34, 211, 238)) : new SolidColorBrush(Color.FromArgb(16, 255, 255, 255)),
                    BorderThickness = new Thickness(isCurrent ? 1.5 : 1),
                    BorderBrush = isCurrent ? new SolidColorBrush(Color.FromRgb(34, 211, 238)) : new SolidColorBrush(Color.FromArgb(30, 255, 255, 255)),
                    Cursor = Cursors.Hand, ToolTip = isCustom ? $"Custom: {label}" : label, Style = (Style)panel.FindResource("VisionWinBtn")
                };
                btn.Content = VectorIcons.CreateVectorPath(key, isCurrent ? new SolidColorBrush(Color.FromRgb(34, 211, 238)) : Brushes.White, 13);
                btn.Click += (_, _) =>
                {
                    Services.AudioFeedbackService.PlayTick();
                    item.IconType = IconType.Vector;
                    item.Icon = key;
                    onChanged();
                    onRebuild();
                };
                grid.Children.Add(btn);
            }

            foreach (var customFile in Services.CustomIconService.GetCustomIcons())
                AddIconButton(customFile, customFile, true);

            foreach (var iconInfo in SystemActionPresets.PresetIcons)
                AddIconButton(iconInfo.key, iconInfo.label, false);

            scroller.Content = grid;
            scrollBox.Child = scroller;
            panel.Children.Add(scrollBox);
        }

        public static void BuildColorSwatches(StackPanel panel, OrbMenuItem item, Action onChanged, Action onRebuild)
        {
            panel.Children.Add(new TextBlock
            {
                Text = LocalizationService.Get("AccentColor"), FontSize = 10, FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromArgb(200, 226, 232, 240)), Margin = new Thickness(0, 4, 0, 0)
            });

            var swatchPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 3, 0, 10) };
            foreach (var hex in SystemActionPresets.ColorSwatches)
            {
                var h = hex;
                var c = (Color)ColorConverter.ConvertFromString(hex);
                bool isCurrent = string.Equals(item.AccentColor, hex, StringComparison.OrdinalIgnoreCase);
                var swatch = new Border
                {
                    Width = 18, Height = 18, CornerRadius = new CornerRadius(9),
                    Background = new SolidColorBrush(c),
                    BorderThickness = new Thickness(isCurrent ? 2 : 1),
                    BorderBrush = isCurrent ? Brushes.White : new SolidColorBrush(Color.FromArgb(80, 255, 255, 255)),
                    Margin = new Thickness(0, 0, 5, 0), Cursor = Cursors.Hand
                };
                swatch.MouseLeftButtonDown += (_, _) => { Services.AudioFeedbackService.PlayTick(); item.AccentColor = h; onChanged(); onRebuild(); };
                swatchPanel.Children.Add(swatch);
            }
            panel.Children.Add(swatchPanel);
        }

        private record CategoryOption(string Key, string Label) { public override string ToString() => Label; }
        private record PresetOption(SystemActionPreset Preset, string Label) { public override string ToString() => Label; }

        public static void BuildCategorizedSystemActionPicker(StackPanel panel, OrbMenuItem item, Action onChanged, Action onRebuild)
        {
            var targetId = item.ActionData ?? SystemActionPresets.All[0].Id;
            var currentPreset = SystemActionPresets.All.FirstOrDefault(a => a.Id.Equals(targetId, StringComparison.OrdinalIgnoreCase))
                                ?? SystemActionPresets.All[0];

            panel.Children.Add(new TextBlock { Text = LocalizationService.Get("ActionCategory"), FontSize = 10, FontWeight = FontWeights.SemiBold, Foreground = new SolidColorBrush(Color.FromArgb(200, 226, 232, 240)), Margin = new Thickness(0, 4, 0, 0) });

            var catOpts = SystemActionPresets.Categories.Select(c => new CategoryOption(c, PresetTranslations.GetCategory(c))).ToArray();
            var categoryCombo = new ComboBox
            {
                Height = 32.0, Margin = new Thickness(0, 3, 0, 8), Style = (Style)panel.FindResource("VisionComboBox"),
                DisplayMemberPath = nameof(CategoryOption.Label), ItemsSource = catOpts,
                SelectedItem = catOpts.FirstOrDefault(o => o.Key.Equals(currentPreset.Category, StringComparison.OrdinalIgnoreCase)) ?? catOpts[0]
            };
            panel.Children.Add(categoryCombo);

            panel.Children.Add(new TextBlock { Text = LocalizationService.Get("SystemCommandPicker"), FontSize = 10, FontWeight = FontWeights.SemiBold, Foreground = new SolidColorBrush(Color.FromArgb(200, 226, 232, 240)), Margin = new Thickness(0, 4, 0, 0) });

            var cmdCombo = new ComboBox { Height = 32.0, Margin = new Thickness(0, 3, 0, 8), Style = (Style)panel.FindResource("VisionComboBox"), DisplayMemberPath = nameof(PresetOption.Label) };

            bool isUpdatingList = false;
            void UpdateCommandList(string category, string? preserveId)
            {
                isUpdatingList = true;
                var filtered = string.Equals(category, "All Categories", StringComparison.OrdinalIgnoreCase)
                    ? SystemActionPresets.All
                    : SystemActionPresets.All.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToArray();
                var pOpts = filtered.Select(p => new PresetOption(p, PresetTranslations.GetLabel(p.Id, p.Label))).ToArray();
                cmdCombo.ItemsSource = pOpts;
                cmdCombo.SelectedItem = pOpts.FirstOrDefault(p => p.Preset.Id.Equals(preserveId, StringComparison.OrdinalIgnoreCase)) ?? pOpts.FirstOrDefault();
                isUpdatingList = false;
            }

            UpdateCommandList(currentPreset.Category, currentPreset.Id);

            categoryCombo.SelectionChanged += (_, _) => { if (categoryCombo.SelectedItem is CategoryOption co) { Services.AudioFeedbackService.PlayTick(); UpdateCommandList(co.Key, item.ActionData); } };
            cmdCombo.SelectionChanged += (_, _) =>
            {
                if (isUpdatingList) return;
                if (cmdCombo.SelectedItem is PresetOption po && !string.Equals(item.ActionData, po.Preset.Id, StringComparison.OrdinalIgnoreCase))
                {
                    Services.AudioFeedbackService.PlayTick();
                    item.ActionData = po.Preset.Id;
                    item.Category = po.Preset.Category;
                    item.Label = po.Label.Split('(')[0].Trim();
                    item.Icon = po.Preset.DefaultIcon;
                    item.IconType = IconType.Vector;
                    onChanged(); onRebuild();
                }
            };

            panel.Children.Add(cmdCombo);
        }
    }
}
