using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
using MouseOrb.Models;
using MouseOrb.Services;
using MouseOrb.UI;

namespace MouseOrb.Settings.Dialogs
{
    public partial class GeneralSettingsModal : Window
    {
        private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string AppRunName = "MouseOrb";

        public GeneralSettingsModal()
        {
            InitializeComponent();
            CloseModalBtn.Content = VectorIcons.CreateVectorPath("close", Brushes.White, 11);
            AddBlacklistIconHost.Content = VectorIcons.CreateVectorPath("plus", Brushes.White, 11);
            Loaded += (_, _) => LoadSettings();
        }

        private void LoadSettings()
        {
            var s = SettingsService.Current;
            var prof = s.Profiles.ElementAtOrDefault(s.ActiveProfileIndex) ?? s.Profiles.FirstOrDefault();
            SensitivitySlider.Value = s.LongPressDurationMs;
            SensitivityLabel.Text = $"{s.LongPressDurationMs} ms";
            SelectComboTag(LanguageCombo, LocalizationService.CurrentLanguage);
            FlowDirection = LocalizationService.CurrentFlowDirection;
            SelectComboTag(TriggerCombo, s.TriggerButton ?? "Right");
            SelectComboTag(HotkeyCombo, s.GlobalHotkey ?? "Alt+Q");
            if (prof != null)
            {
                InteractionModeCombo.SelectedIndex = (prof.Mode == InteractionMode.Hover) ? 1 : 0;
                HoverDwellSlider.Value = prof.HoverTimerMs;
                HoverDwellLabel.Text = $"{prof.HoverTimerMs} ms";
                HoverTimerRow.Visibility = (prof.Mode == InteractionMode.Hover) ? Visibility.Visible : Visibility.Collapsed;
            }
            SoundCheck.IsChecked = s.SoundEffectsEnabled;
            AutostartCheck.IsChecked = IsStartupEnabled();
            UpdateCenter.InitializeState();
            ApplyLocalization();
            RenderBlacklist();
        }

        private void ApplyLocalization()
        {
            Title = ModalHeaderTitle.Text = LocalizationService.Get("PreferencesTitle");
            ModalHeaderDesc.Text = LocalizationService.Get("PreferencesDesc");
            LanguageSecTitle.Text = LocalizationService.Get("LanguageSection");
            LanguageLabelTxt.Text = LocalizationService.Get("LanguageLabel");
            LanguageDescTxt.Text = LocalizationService.Get("LanguageDesc");
            TriggerSecTitle.Text = LocalizationService.Get("TriggerSection");
            TriggerButtonLabelTxt.Text = LocalizationService.Get("TriggerButtonLabel");
            TriggerButtonDescTxt.Text = LocalizationService.Get("TriggerButtonDesc");
            TriggerItemRight.Content = LocalizationService.Get("RightClick"); TriggerItemMiddle.Content = LocalizationService.Get("MiddleClick"); TriggerItemLeft.Content = LocalizationService.Get("LeftClick");
            HoldSensitivityLabelTxt.Text = LocalizationService.Get("HoldSensitivityLabel");
            HoldSensitivityDescTxt.Text = LocalizationService.Get("HoldSensitivityDesc");
            InteractionModeLabelTxt.Text = LocalizationService.Get("InteractionModeLabel");
            InteractionModeDescTxt.Text = LocalizationService.Get("InteractionModeDesc");
            ModeItemDirect.Content = LocalizationService.Get("DirectClick"); ModeItemHover.Content = LocalizationService.Get("AutoHover");
            HoverDwellLabelTxt.Text = LocalizationService.Get("HoverDwellTitle");
            HoverDwellDescTxt.Text = LocalizationService.Get("HoverDwellDesc");
            GlobalHotkeyLabelTxt.Text = LocalizationService.Get("GlobalHotkeyTitle");
            GlobalHotkeyDescTxt.Text = LocalizationService.Get("GlobalHotkeyDesc");
            BlacklistSecTitle.Text = LocalizationService.Get("BlacklistTitle");
            BlacklistSecDesc.Text = LocalizationService.Get("BlacklistDesc");
            AddBlacklistBtnText.Text = LocalizationService.Get("AddBlacklistBtn").TrimStart('+', ' ');
            SoundLabelTxt.Text = LocalizationService.Get("SoundEffectsLabel");
            SoundDescTxt.Text = LocalizationService.Get("SoundEffectsDesc");
            AutostartLabelTxt.Text = LocalizationService.Get("StartWithWindowsLabel");
            AutostartDescTxt.Text = LocalizationService.Get("StartWithWindowsDesc");
            UpdateCenter.ApplyLocalization();
            ResetDefaultsBtn.Content = LocalizationService.Get("ResetDefaultsBtn"); DoneCloseBtn.Content = LocalizationService.Get("DoneButton");
        }

        private static void SelectComboTag(ComboBox combo, string tag)
        {
            for (int i = 0; i < combo.Items.Count; i++)
                if (combo.Items[i] is ComboBoxItem cbi && string.Equals(cbi.Tag?.ToString(), tag, StringComparison.OrdinalIgnoreCase))
                { combo.SelectedIndex = i; return; }
        }

        private void SensitivitySlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (SensitivityLabel == null) return;
            int ms = (int)e.NewValue;
            SensitivityLabel.Text = $"{ms} ms";
            SettingsService.Current.LongPressDurationMs = ms;
            SettingsService.Save();
            App.UpdateDetectorSensitivity(ms);
        }

        private void LanguageCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LanguageCombo?.SelectedItem is ComboBoxItem cbi && cbi.Tag is string lang && LocalizationService.CurrentLanguage != lang)
            {
                AudioFeedbackService.PlayTick();
                LocalizationService.SetLanguage(lang);
                FlowDirection = LocalizationService.CurrentFlowDirection;
                ApplyLocalization();
                RenderBlacklist();
            }
        }

        private void TriggerCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TriggerCombo.SelectedItem is ComboBoxItem cbi && cbi.Tag is string tag)
            { AudioFeedbackService.PlayTick(); SettingsService.Current.TriggerButton = tag; SettingsService.Save(); App.UpdateTrigger(tag); }
        }

        private void HotkeyCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (HotkeyCombo.SelectedItem is ComboBoxItem cbi && cbi.Tag is string tag)
            { AudioFeedbackService.PlayTick(); SettingsService.Current.GlobalHotkey = tag; SettingsService.Save(); }
        }

        private void InteractionModeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var prof = SettingsService.Current.Profiles.ElementAtOrDefault(SettingsService.Current.ActiveProfileIndex);
            if (prof == null) return;
            AudioFeedbackService.PlayTick();
            bool isHover = (InteractionModeCombo.SelectedIndex == 1);
            prof.Mode = isHover ? InteractionMode.Hover : InteractionMode.Click;
            if (HoverTimerRow != null) HoverTimerRow.Visibility = isHover ? Visibility.Visible : Visibility.Collapsed;
            SettingsService.Save();
        }

        private void HoverDwellSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (HoverDwellLabel == null) return;
            int ms = (int)e.NewValue;
            HoverDwellLabel.Text = $"{ms} ms";
            var prof = SettingsService.Current.Profiles.ElementAtOrDefault(SettingsService.Current.ActiveProfileIndex);
            if (prof != null) { prof.HoverTimerMs = ms; SettingsService.Save(); }
        }

        private void SoundCheck_Changed(object sender, RoutedEventArgs e)
        {
            bool on = (SoundCheck.IsChecked == true);
            SettingsService.Current.SoundEffectsEnabled = on;
            SettingsService.Save();
            if (on) AudioFeedbackService.PlayTick();
        }

        private void RenderBlacklist()
        {
            BlacklistHost.Children.Clear();
            var list = SettingsService.Current.Blacklist;
            if (list.Count == 0)
            {
                BlacklistHost.Children.Add(new TextBlock { Text = LocalizationService.Get("BlacklistEmpty"), FontSize = 11, Foreground = new SolidColorBrush(Color.FromRgb(148, 163, 184)), Margin = new Thickness(0, 4, 0, 4) });
                return;
            }
            foreach (var app in list)
            {
                var row = new Grid { Margin = new Thickness(0, 2, 0, 2) };
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                var nameTb = new TextBlock { Text = app, FontSize = 11.5, Foreground = Brushes.White, VerticalAlignment = VerticalAlignment.Center };
                var delBtn = new Button { Content = VectorIcons.CreateVectorPath("close", new SolidColorBrush(Color.FromRgb(248, 113, 113)), 10), Style = (Style)FindResource("VisionWinBtn"), Width = 22, Height = 22 };
                string captured = app;
                delBtn.Click += (_, _) => { AudioFeedbackService.PlayTick(); SettingsService.Current.Blacklist.Remove(captured); SettingsService.Save(); RenderBlacklist(); };
                Grid.SetColumn(nameTb, 0); Grid.SetColumn(delBtn, 1);
                row.Children.Add(nameTb); row.Children.Add(delBtn);
                BlacklistHost.Children.Add(row);
            }
        }

        private void AddBlacklistBtn_Click(object sender, RoutedEventArgs e)
        {
            AudioFeedbackService.PlayTick();
            var dlg = new OpenFileDialog { Filter = "Executables (*.exe)|*.exe|All Files (*.*)|*.*", Title = "Select App to Blacklist" };
            if (dlg.ShowDialog() == true)
            {
                string procName = Path.GetFileName(dlg.FileName).ToLowerInvariant();
                if (!SettingsService.Current.Blacklist.Contains(procName))
                { SettingsService.Current.Blacklist.Add(procName); SettingsService.Save(); RenderBlacklist(); }
            }
        }

        private void AutostartCheck_Changed(object sender, RoutedEventArgs e)
        {
            AudioFeedbackService.PlayTick();
            bool enable = (AutostartCheck.IsChecked == true);
            SetStartup(enable);
            SettingsService.Current.StartWithWindows = enable;
            SettingsService.Save();
        }

        private static bool IsStartupEnabled()
        {
            try { using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, false); return key?.GetValue(AppRunName) != null; }
            catch { return false; }
        }

        private static void SetStartup(bool enable)
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, true);
                if (key == null) return;
                if (enable) { string exePath = Environment.ProcessPath ?? ""; if (!string.IsNullOrEmpty(exePath)) key.SetValue(AppRunName, $"\"{exePath}\" --startup"); }
                else key.DeleteValue(AppRunName, false);
            }
            catch { }
        }

        private void RestoreDefaults_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show(LocalizationService.Get("ResetDefaultsConfirm"), LocalizationService.Get("ResetDefaultsTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            { AudioFeedbackService.PlayConfirm(); SettingsService.ResetToDefaults(); LoadSettings(); }
        }

        private void CloseModalBtn_Click(object sender, RoutedEventArgs e) { AudioFeedbackService.PlayTick(); Close(); }
    }
}
