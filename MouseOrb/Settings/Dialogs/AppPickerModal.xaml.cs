using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;
using MouseOrb.Models;
using MouseOrb.Services;
using MouseOrb.UI;

namespace MouseOrb.Settings.Dialogs
{
    public partial class AppPickerModal : Window
    {
        private readonly Profile _profile;
        private readonly Action _onUpdated;
        private List<InstalledAppItem> _allInstalled = new();

        private static readonly (string Name, string Exe)[] Presets = new[]
        {
            ("VS Code", "code.exe"), ("Figma", "figma.exe"), ("Chrome", "chrome.exe"),
            ("Spotify", "spotify.exe"), ("Discord", "discord.exe"), ("Blender", "blender.exe"),
            ("Photoshop", "photoshop.exe"), ("Terminal", "windowsterminal.exe")
        };

        public AppPickerModal(Profile profile, Action onUpdated)
        {
            InitializeComponent();
            _profile = profile;
            _onUpdated = onUpdated;
            FlowDirection = LocalizationService.CurrentFlowDirection;
            Title = AutoSwitchHeaderTitle.Text = LocalizationService.Get("AutoSwitchTitle");
            SubtitleTb.Text = LocalizationService.Get("AutoSwitchDesc");
            SearchPlaceholder.Text = LocalizationService.Get("FilterAppsPlaceholder");
            PopularPresetsTitle.Text = LocalizationService.Get("PopularPresets");
            EmptyAppsTb.Text = LocalizationService.Get("NoMatchingApps");
            UnlinkBtn.Content = LocalizationService.Get("RemoveLink");
            BrowseDiskBtnText.Text = LocalizationService.Get("BrowseExe");
            CloseBtn.Content = VectorIcons.CreateVectorPath("close", Brushes.White, 10);

            UpdateLinkBadge();
            BuildPresets();
            _allInstalled = InstalledAppScanner.ScanInstalledApps();
            RenderFilteredApps();
        }

        private void UpdateLinkBadge()
        {
            bool hasLink = _profile.TargetApps.Count > 0;
            CurrentLinkBadge.Visibility = hasLink ? Visibility.Visible : Visibility.Collapsed;
            if (hasLink) CurrentLinkText.Text = string.Join(", ", _profile.TargetApps);
            UnlinkBtn.IsEnabled = hasLink;
            UnlinkBtn.Opacity = hasLink ? 1.0 : 0.35;
        }

        private void BuildPresets()
        {
            PresetsHost.Children.Clear();
            foreach (var (name, exe) in Presets)
            {
                bool isLinked = _profile.TargetApps.Contains(exe, StringComparer.OrdinalIgnoreCase);
                var chip = new Border
                {
                    Background = isLinked ? new SolidColorBrush(Color.FromArgb(40, 34, 211, 238)) : new SolidColorBrush(Color.FromArgb(20, 255, 255, 255)),
                    BorderBrush = isLinked ? new SolidColorBrush(Color.FromRgb(34, 211, 238)) : new SolidColorBrush(Color.FromArgb(30, 255, 255, 255)),
                    BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12),
                    Padding = new Thickness(10, 3, 10, 3), Margin = new Thickness(0, 0, 6, 6), Cursor = Cursors.Hand
                };
                chip.Child = new TextBlock { Text = name, FontSize = 10.5, FontWeight = FontWeights.SemiBold, Foreground = isLinked ? new SolidColorBrush(Color.FromRgb(34, 211, 238)) : Brushes.White };
                string capturedExe = exe;
                chip.MouseLeftButtonDown += (_, _) => SelectApp(capturedExe);
                PresetsHost.Children.Add(chip);
            }
        }

        private void RenderFilteredApps()
        {
            RunningAppsHost.Children.Clear();
            string query = SearchTb.Text.Trim().ToLowerInvariant();
            var filtered = _allInstalled.Where(a => string.IsNullOrEmpty(query) || a.Name.ToLowerInvariant().Contains(query) || a.ExeName.Contains(query));
            var sorted = filtered.OrderByDescending(a => _profile.TargetApps.Contains(a.ExeName, StringComparer.OrdinalIgnoreCase))
                                 .ThenBy(a => a.Name).ToList();

            EmptyAppsTb.Visibility = sorted.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            foreach (var app in sorted)
            {
                bool isLinked = _profile.TargetApps.Contains(app.ExeName, StringComparer.OrdinalIgnoreCase);
                var row = new Border
                {
                    Background = isLinked ? new SolidColorBrush(Color.FromArgb(30, 34, 211, 238)) : new SolidColorBrush(Color.FromArgb(10, 255, 255, 255)),
                    BorderBrush = isLinked ? new SolidColorBrush(Color.FromRgb(34, 211, 238)) : Brushes.Transparent,
                    BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(10, 6, 10, 6), Margin = new Thickness(0, 2, 0, 2), Cursor = Cursors.Hand
                };

                row.MouseEnter += (_, _) => { if (!isLinked) row.Background = new SolidColorBrush(Color.FromArgb(25, 255, 255, 255)); };
                row.MouseLeave += (_, _) => { if (!isLinked) row.Background = new SolidColorBrush(Color.FromArgb(10, 255, 255, 255)); };

                var grid = new Grid();
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var textSp = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                textSp.Children.Add(new TextBlock { Text = app.Name, FontSize = 11.5, FontWeight = FontWeights.SemiBold, Foreground = Brushes.White });
                textSp.Children.Add(new TextBlock { Text = app.ExeName, FontSize = 10, Foreground = new SolidColorBrush(Color.FromRgb(148, 163, 184)), Margin = new Thickness(0, 1, 0, 0) });
                Grid.SetColumn(textSp, 0); grid.Children.Add(textSp);

                var actionBtn = new Border
                {
                    Background = isLinked ? new SolidColorBrush(Color.FromArgb(40, 34, 211, 238)) : new SolidColorBrush(Color.FromArgb(20, 255, 255, 255)),
                    BorderBrush = isLinked ? new SolidColorBrush(Color.FromRgb(34, 211, 238)) : new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)),
                    BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(6),
                    Padding = new Thickness(10, 4, 10, 4), VerticalAlignment = VerticalAlignment.Center
                };
                actionBtn.Child = new TextBlock { Text = isLinked ? LocalizationService.Get("AppLinked") : LocalizationService.Get("LinkApp"), FontSize = 10, FontWeight = FontWeights.Bold, Foreground = isLinked ? new SolidColorBrush(Color.FromRgb(34, 211, 238)) : Brushes.White };
                Grid.SetColumn(actionBtn, 1); grid.Children.Add(actionBtn);

                string exe = app.ExeName;
                row.MouseLeftButtonDown += (_, _) => SelectApp(exe);
                row.Child = grid;
                RunningAppsHost.Children.Add(row);
            }
            AppsScrollViewer?.ScrollToTop();
        }

        private void SelectApp(string exe)
        {
            if (!_profile.TargetApps.Contains(exe, StringComparer.OrdinalIgnoreCase))
            {
                _profile.TargetApps.Clear();
                _profile.TargetApps.Add(exe);
                AudioFeedbackService.PlayConfirm();
            }
            else
            {
                _profile.TargetApps.Remove(exe);
                AudioFeedbackService.PlayTick();
            }
            SettingsService.Save();
            _onUpdated();
            Close();
        }

        private void SearchTb_TextChanged(object sender, TextChangedEventArgs e)
        {
            SearchPlaceholder.Visibility = string.IsNullOrEmpty(SearchTb.Text) ? Visibility.Visible : Visibility.Collapsed;
            RenderFilteredApps();
        }

        private void UnlinkBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_profile.TargetApps.Count == 0) return;
            _profile.TargetApps.Clear();
            SettingsService.Save();
            AudioFeedbackService.PlayTick();
            UpdateLinkBadge();
            BuildPresets();
            RenderFilteredApps();
            _onUpdated();
        }

        private void BrowseDiskBtn_Click(object sender, RoutedEventArgs e)
        {
            AudioFeedbackService.PlayTick();
            var dlg = new OpenFileDialog { Filter = "Executables (*.exe)|*.exe|All Files (*.*)|*.*", Title = "Select Application to Link" };
            if (dlg.ShowDialog() == true)
            {
                string exe = Path.GetFileName(dlg.FileName).ToLowerInvariant();
                SelectApp(exe);
            }
        }

        private void CloseBtn_Click(object sender, RoutedEventArgs e) { AudioFeedbackService.PlayTick(); Close(); }
    }
}
