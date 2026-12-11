using System;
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
    public partial class WorkspaceIconPickerModal : Window
    {
        private readonly Profile _profile;
        private readonly Action _onUpdated;

        public WorkspaceIconPickerModal(Profile profile, Action onUpdated)
        {
            _profile = profile;
            _onUpdated = onUpdated;
            InitializeComponent();
            FlowDirection = LocalizationService.CurrentFlowDirection;
            Title = HeaderTitleTb.Text = LocalizationService.Get("WorkspaceIconTitle");
            SubtitleTb.Text = LocalizationService.Get("WorkspaceIconDesc", _profile.Name);
            SearchPlaceholder.Text = LocalizationService.Get("SearchGlyphs");
            ImportBtn.Content = LocalizationService.Get("ImportCustom");
            CustomSectionLabel.Text = LocalizationService.Get("CustomIconsHeader");
            PresetSectionLabel.Text = LocalizationService.Get("PresetIconsHeader");
            StatusTb.Text = LocalizationService.Get("ClickIconToApply");
            DoneBtn.Content = LocalizationService.Get("DoneButton");
            CloseBtn.Content = VectorIcons.CreateVectorPath("close", Brushes.White, 10);
            MouseDown += (_, e) => { if (e.ChangedButton == MouseButton.Left) DragMove(); };

            if (Owner == null)
            {
                WindowStartupLocation = WindowStartupLocation.CenterScreen;
            }

            RenderIcons();
        }

        private void RenderIcons(string filter = "")
        {
            CustomIconsHost.Children.Clear();
            IconsHost.Children.Clear();
            string q = filter.Trim().ToLowerInvariant();

            var customIcons = CustomIconService.GetCustomIcons();
            int customCount = 0;
            foreach (var customFile in customIcons)
            {
                if (!string.IsNullOrEmpty(q) && !customFile.ToLowerInvariant().Contains(q)) continue;
                AddIconButton(customFile, customFile, isCustom: true, CustomIconsHost);
                customCount++;
            }

            bool hasCustom = customCount > 0;
            CustomSectionLabel.Visibility = hasCustom ? Visibility.Visible : Visibility.Collapsed;
            CustomIconsHost.Visibility = hasCustom ? Visibility.Visible : Visibility.Collapsed;

            foreach (var (key, label) in SystemActionPresets.PresetIcons)
            {
                if (!string.IsNullOrEmpty(q) && !key.ToLowerInvariant().Contains(q) && !label.ToLowerInvariant().Contains(q)) continue;
                AddIconButton(key, label, isCustom: false, IconsHost);
            }
        }

        private void AddIconButton(string key, string label, bool isCustom, Panel host)
        {
            bool isCurrent = string.Equals(_profile.Icon, key, StringComparison.OrdinalIgnoreCase);
            var btn = new Button
            {
                Width = 32, Height = 32, Margin = new Thickness(3),
                Background = isCurrent ? new SolidColorBrush(Color.FromArgb(50, 34, 211, 238)) : new SolidColorBrush(Color.FromArgb(16, 255, 255, 255)),
                BorderThickness = new Thickness(isCurrent ? 1.5 : 1),
                BorderBrush = isCurrent ? new SolidColorBrush(Color.FromRgb(34, 211, 238)) : new SolidColorBrush(Color.FromArgb(30, 255, 255, 255)),
                Cursor = Cursors.Hand, ToolTip = isCustom ? $"Custom: {label} (Right-click to delete)" : label,
                Style = (Style)FindResource("VisionWinBtn")
            };

            if (isCustom)
            {
                var cm = new ContextMenu();
                var delItem = new MenuItem { Header = LocalizationService.Get("DeleteIcon") };
                delItem.Click += (_, _) =>
                {
                    CustomIconService.DeleteCustomIcon(key);
                    if (string.Equals(_profile.Icon, key, StringComparison.OrdinalIgnoreCase))
                    {
                        _profile.Icon = "desktop";
                        SettingsService.Save();
                        _onUpdated();
                    }
                    RenderIcons(SearchTb.Text);
                };
                cm.Items.Add(delItem);
                btn.ContextMenu = cm;
            }

            var brush = isCurrent ? new SolidColorBrush(Color.FromRgb(34, 211, 238)) : Brushes.White;
            btn.Content = VectorIcons.CreateVectorPath(key, brush, 15);

            btn.Click += (_, _) =>
            {
                _profile.Icon = key;
                SettingsService.Save();
                AudioFeedbackService.PlayTick();
                _onUpdated();
                Close();
            };

            host.Children.Add(btn);
        }

        private void SearchTb_TextChanged(object sender, TextChangedEventArgs e)
        {
            SearchPlaceholder.Visibility = string.IsNullOrEmpty(SearchTb.Text) ? Visibility.Visible : Visibility.Collapsed;
            RenderIcons(SearchTb.Text);
        }

        private void ImportFile_Click(object sender, RoutedEventArgs e)
        {
            AudioFeedbackService.PlayTick();
            var dlg = new OpenFileDialog
            {
                Filter = "Icons & Images (*.svg;*.png;*.ico;*.jpg)|*.svg;*.png;*.ico;*.jpg|All Files (*.*)|*.*",
                Title = "Select Custom Workspace Icon"
            };
            if (dlg.ShowDialog() == true)
            {
                var imported = CustomIconService.ImportCustomIcon(dlg.FileName);
                if (imported != null)
                {
                    _profile.Icon = imported;
                    SettingsService.Save();
                    AudioFeedbackService.PlayTick();
                    _onUpdated();
                    Close();
                }
            }
        }

        private void CloseBtn_Click(object sender, RoutedEventArgs e) { AudioFeedbackService.PlayTick(); Close(); }
    }
}
