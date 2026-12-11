using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Microsoft.Win32;
using MouseOrb.Models;
using MouseOrb.Services;
using MouseOrb.Settings.Controllers;
using MouseOrb.Settings.Dialogs;
using MouseOrb.UI;

namespace MouseOrb.Settings
{
    public partial class SettingsWindow : Window
    {
        private static readonly Brush CyanBrush = new SolidColorBrush(Color.FromRgb(34, 211, 238)), MutedBrush = new SolidColorBrush(Color.FromRgb(148, 163, 184)), ActiveTextBrush = Brushes.White;
        private static readonly Brush ActivePillBg = new SolidColorBrush(Color.FromArgb(50, 255, 255, 255)), ActivePillBorder = new SolidColorBrush(Color.FromArgb(90, 255, 255, 255)), IdlePillBg = new SolidColorBrush(Color.FromArgb(18, 255, 255, 255)), IdlePillBorder = new SolidColorBrush(Color.FromArgb(38, 255, 255, 255));

        private Profile? _activeProfile;
        private OrbMenuItem? _selectedItem;

        private readonly ProfileBarController _profileBarController;
        private readonly SpatialOrbitRenderer _orbitRenderer;
        private readonly SectorInspectorController _inspectorController;
        private readonly WindowPlacementController _placementController;

        public SettingsWindow()
        {
            InitializeComponent();
            HeaderBrandHost.Content = MouseOrbBrand.CreateBrandLockup(30, 18);
            GeneralSettingsBtn.Content = VectorIcons.CreateVectorPath("settings", Brushes.White, 14);

            _placementController = new WindowPlacementController(this, WindowOuterGrid, MasterShell, ModalBackdrop, MaximizeBtn, MaximizeIconHost);
            _profileBarController = new ProfileBarController(ProfilePillHost, AddWorkspaceHost, ProfileScrollViewer, OnProfileChanged);
            _orbitRenderer = new SpatialOrbitRenderer(SpatialOrbitCanvas, OnItemSelected, (m, t) => AddAction(m, t), OnDeleteItem);
            _inspectorController = new SectorInspectorController(InspectorPanel, OnItemModified, CloseInspector, OnDeleteItem);

            Loaded += (_, _) => { Refresh(); _placementController.UpdateVisuals(); };
            LocalizationService.LanguageChanged += () => Dispatcher.Invoke(Refresh);
        }

        private void Refresh()
        {
            var s = SettingsService.Current;
            FlowDirection = LocalizationService.CurrentFlowDirection;
            SectorInspectorSheet.FlowDirection = LocalizationService.CurrentFlowDirection;
            SectorInspectorSheet.HorizontalAlignment = LocalizationService.IsArabic ? HorizontalAlignment.Left : HorizontalAlignment.Right;
            SectorInspectorSheet.Margin = new Thickness(LocalizationService.IsArabic ? 10 : 0, 10, LocalizationService.IsArabic ? 0 : 10, 10);
            Title = LocalizationService.Get("AppTitle");
            MacroStudioBtnText.Text = LocalizationService.Get("MacroStudio");
            MacroStudioBtn.ToolTip = LocalizationService.Get("MacroStudioTooltip");
            GeneralSettingsBtn.ToolTip = LocalizationService.Get("PreferencesTooltip");
            MinimizeBtn.ToolTip = LocalizationService.Get("Minimize");
            CloseBtn.ToolTip = LocalizationService.Get("Close");
            _placementController.UpdateVisuals();
            ExportBackupBtn.Content = LocalizationService.Get("ExportBackup");
            ExportBackupBtn.ToolTip = LocalizationService.Get("ExportBackupTooltip");
            ImportBackupBtn.Content = LocalizationService.Get("ImportBackup");
            ImportBackupBtn.ToolTip = LocalizationService.Get("ImportBackupTooltip");
            _activeProfile = s.Profiles.ElementAtOrDefault(s.ActiveProfileIndex) ?? s.Profiles.FirstOrDefault();
            _profileBarController.Rebuild(_activeProfile);

            if (_activeProfile != null)
            {
                var visibleItems = _activeProfile.DualOrbitEnabled ? _activeProfile.Items : _activeProfile.Items.Take(8).ToList();
                if (_selectedItem == null || !visibleItems.Contains(_selectedItem))
                    _selectedItem = visibleItems.FirstOrDefault();

                _orbitRenderer.Render(_activeProfile, _selectedItem);

                if (_selectedItem != null)
                {
                    EditActionBtn.Visibility = Visibility.Visible;
                    UpdateCenterDisplay(_selectedItem);
                    if (SectorInspectorSheet.Visibility == Visibility.Visible)
                        _inspectorController.Build(_selectedItem, _activeProfile);
                }
                else
                {
                    EditActionBtn.Visibility = Visibility.Collapsed;
                    CenterCategoryLabel.Text = LocalizationService.Get("OrbitEmpty");
                    CenterCategoryLabel.Foreground = CyanBrush;
                    CenterActionTitle.Text = LocalizationService.Get("WorkspaceEmpty");
                    CenterActionDesc.Text = LocalizationService.Get("CompassOrSpoke");
                    CenterActionHotkey.Text = LocalizationService.Get("SlotsCount", 0, _activeProfile.DualOrbitEnabled ? 16 : 8);
                    CloseInspector();
                }
                UpdateAutoSwitchPill();
                UpdateInteractionModePill();
                UpdateOrbitLayoutPill();
            }
        }

        private void OnProfileChanged() { _selectedItem = null; _orbitRenderer.CollapseAdd(); Refresh(); }

        private void OnItemSelected(OrbMenuItem item)
        {
            _selectedItem = item;
            AudioFeedbackService.PlayTick();
            _orbitRenderer.Render(_activeProfile, _selectedItem);
            UpdateCenterDisplay(item);
            if (SectorInspectorSheet.Visibility == Visibility.Visible && _activeProfile != null)
                _inspectorController.Build(item, _activeProfile);
        }

        private void OnDeleteItem(OrbMenuItem item)
        {
            if (_activeProfile == null || _activeProfile.Items.Count <= 1) return;
            int idx = _activeProfile.Items.IndexOf(item);
            if (idx < 0) return;
            if (_activeProfile.DualOrbitEnabled && _activeProfile.Items.Count > 8 && idx < 8)
            {
                var promo = _activeProfile.Items[8];
                if (MessageBox.Show(LocalizationService.Get("PromoteOuterMessage", promo.Label), LocalizationService.Get("PromoteOuterTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            }
            AudioFeedbackService.PlayTick();
            _activeProfile.Items.Remove(item);
            SettingsService.Save();
            _selectedItem = _activeProfile.Items.FirstOrDefault();
            CloseInspector();
            Refresh();
        }

        private void OnItemModified()
        {
            _orbitRenderer.Render(_activeProfile, _selectedItem);
            if (_selectedItem != null) UpdateCenterDisplay(_selectedItem);
        }

        private void UpdateCenterDisplay(OrbMenuItem item)
        {
            var accentColor = SpatialOrbitRenderer.ParseColor(item.AccentColor) ?? Color.FromRgb(34, 211, 238);
            CenterCategoryLabel.Foreground = new SolidColorBrush(accentColor);
            CenterCategoryLabel.Text = string.IsNullOrEmpty(item.Category) ? item.ActionType.ToString().ToUpperInvariant() : item.Category.ToUpperInvariant();
            CenterActionTitle.Text = item.Label;
            CenterActionDesc.Text = GetActionDesc(item);
            CenterActionHotkey.Text = FormatHotkey(item);
            CenterSunShadow.Color = accentColor;
            EditActionBtnText.Text = item.ActionType == ActionType.MacroSimple ? LocalizationService.Get("EditMacro") : LocalizationService.Get("EditAction");
        }

        public void AddAction(bool isMacro = false, int tier = 0)
        {
            if (_activeProfile == null) return;
            int maxCap = _activeProfile.DualOrbitEnabled ? 16 : 8;
            if (_activeProfile.Items.Count >= maxCap)
            {
                MessageBox.Show(LocalizationService.Get("WorkspaceFullMessage", maxCap), LocalizationService.Get("WorkspaceFullTitle"), MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            int resolvedTier = _activeProfile.Items.Count >= 8 ? 1 : 0;
            var newItem = new OrbMenuItem {
                Label = isMacro ? "New Macro" : "New Action", ActionType = isMacro ? ActionType.MacroSimple : ActionType.SystemAction,
                ActionData = isMacro ? "[{\"Type\":0,\"Value\":\"Ctrl+Shift+P\"}]" : "screenshot_region", Icon = isMacro ? "zap" : "screenshot",
                AccentColor = isMacro ? "#F59E0B" : (resolvedTier == 1 ? "#A855F7" : "#22D3EE"), Category = isMacro ? "MACRO" : "SYSTEM", OrbitTier = resolvedTier
            };

            _activeProfile.Items.Add(newItem);
            SettingsService.Save();
            _selectedItem = newItem;
            Refresh();

            _inspectorController.Build(newItem, _activeProfile);
            OrbAnimationHelper.AnimateSheetOpen(SectorInspectorSheet, InspectorTranslate, LocalizationService.IsArabic);
        }

        private static string GetActionDesc(OrbMenuItem item) => item.ActionType switch {
            ActionType.SystemAction => PresetTranslations.GetLabel(item.ActionData ?? "", LocalizationService.Get("SystemCommand")),
            ActionType.MacroSimple => LocalizationService.Get("MacroSequenceDesc"),
            ActionType.KeyboardShortcut => LocalizationService.Get("ShortcutDesc", item.ActionData ?? ""),
            _ => string.IsNullOrEmpty(item.ActionData) ? LocalizationService.Get("OrbitalAction") : LocalizationService.Get("TargetDesc", item.ActionData)
        };

        private static string FormatHotkey(OrbMenuItem item) => RadialMenuBuilder.FormatActionShortcut(item);
        private void OpenInspector_Click(object s, RoutedEventArgs e) { AudioFeedbackService.PlayTick(); _selectedItem ??= _activeProfile?.Items.FirstOrDefault(); if (_selectedItem != null && _activeProfile != null) { _inspectorController.Build(_selectedItem, _activeProfile); OrbAnimationHelper.AnimateSheetOpen(SectorInspectorSheet, InspectorTranslate, LocalizationService.IsArabic); } }
        private void CloseInspector() { AudioFeedbackService.PlayTick(); OrbAnimationHelper.AnimateSheetClose(SectorInspectorSheet, InspectorTranslate, LocalizationService.IsArabic); }
        public bool? ShowModal(Window modal)
        {
            AudioFeedbackService.PlayTick();
            SetModalBackdrop(true);
            try { modal.Owner = this; return modal.ShowDialog(); }
            finally { SetModalBackdrop(false); }
        }

        public void SetModalBackdrop(bool active) => OrbAnimationHelper.AnimateModalBackdrop(ModalBackdrop, MainContentGrid, active);

        private void GeneralSettingsBtn_Click(object s, RoutedEventArgs e) { ShowModal(new GeneralSettingsModal()); Refresh(); }
        private void MacroStudioBtn_Click(object s, RoutedEventArgs e) { ShowModal(new MacroStudioModal(Refresh)); Refresh(); }
        private void AutoSwitchBtn_Click(object s, RoutedEventArgs e) { if (_activeProfile != null) { ShowModal(new AppPickerModal(_activeProfile, Refresh)); Refresh(); } }

        private static void ApplyPillState(Button btn, Path icon, TextBlock txt, bool active, string activeText, string idleText)
        {
            txt.Text = active ? activeText : idleText;
            txt.Foreground = icon.Stroke = active ? ActiveTextBrush : MutedBrush;
            btn.Background = active ? ActivePillBg : IdlePillBg;
            btn.BorderBrush = active ? ActivePillBorder : IdlePillBorder;
        }

        private void UpdateAutoSwitchPill() { if (_activeProfile == null) return; AutoSwitchBtn.ToolTip = LocalizationService.Get("AutoSwitchTooltip"); ApplyPillState(AutoSwitchBtn, AutoSwitchIcon, AutoSwitchText, _activeProfile.TargetApps.Count > 0, $"{LocalizationService.Get("AutoSwitch")}: {_activeProfile.TargetApps.FirstOrDefault()}", LocalizationService.Get("AutoSwitchOff")); }

        private void InteractionModeBtn_Click(object s, RoutedEventArgs e)
        {
            if (_activeProfile == null) return;
            AudioFeedbackService.PlayTick();
            bool switchToHover = (_activeProfile.Mode == InteractionMode.Click);
            _activeProfile.Mode = switchToHover ? InteractionMode.Hover : InteractionMode.Click;
            if (switchToHover) _activeProfile.HoverTimerMs = 600;
            SettingsService.Save();
            UpdateInteractionModePill();
        }

        private void UpdateInteractionModePill() { if (_activeProfile == null) return; InteractionModeBtn.ToolTip = LocalizationService.Get("ModeTooltip"); ApplyPillState(InteractionModeBtn, InteractionModeIcon, InteractionModeText, _activeProfile.Mode == InteractionMode.Hover, LocalizationService.Get("ModeHover", _activeProfile.HoverTimerMs > 0 ? _activeProfile.HoverTimerMs : 600), LocalizationService.Get("ModeClick")); }

        private void UpdateOrbitLayoutPill() { if (_activeProfile == null) return; OrbitLayoutBtn.ToolTip = LocalizationService.Get("LayoutTooltip"); GeneralSettingsBtn.ToolTip = LocalizationService.Get("PreferencesTooltip"); ApplyPillState(OrbitLayoutBtn, OrbitLayoutIcon, OrbitLayoutText, _activeProfile.DualOrbitEnabled, LocalizationService.Get("DualOrbit"), LocalizationService.Get("SingleOrbit")); }

        private void OrbitLayoutBtn_Click(object s, RoutedEventArgs e)
        {
            if (_activeProfile == null) return;
            AudioFeedbackService.PlayTick();
            _activeProfile.DualOrbitEnabled = !_activeProfile.DualOrbitEnabled;
            if (!_activeProfile.DualOrbitEnabled && _activeProfile.Items.Count > 8)
            {
                if (MessageBox.Show(LocalizationService.Get("SingleOrbitTrimMessage", _activeProfile.Items.Count, _activeProfile.Items.Count - 8), LocalizationService.Get("SingleOrbitTrimTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                { _activeProfile.Items = _activeProfile.Items.Take(8).ToList(); _selectedItem = _activeProfile.Items.FirstOrDefault(); }
            }
            SettingsService.Save();
            Refresh();
        }

        private void MasterShell_MouseDown(object s, MouseButtonEventArgs e) => _placementController.OnShellMouseDown(e);
        private void TitleBar_MouseDown(object s, MouseButtonEventArgs e) => _placementController.OnTitleBarMouseDown(e);
        private void Maximize_Click(object s, RoutedEventArgs e) => _placementController.ToggleMaximize();
        private void Minimize_Click(object s, RoutedEventArgs e) { AudioFeedbackService.PlayTick(); WindowState = WindowState.Minimized; }
        private void Close_Click(object s, RoutedEventArgs e) { AudioFeedbackService.PlayTick(); Hide(); }
        private void ProfileScrollViewer_PreviewMouseWheel(object s, MouseWheelEventArgs e) { if (ProfileScrollViewer.ScrollableWidth > 0) { ProfileScrollViewer.ScrollToHorizontalOffset(ProfileScrollViewer.HorizontalOffset - (e.Delta > 0 ? 52 : -52)); e.Handled = true; } }

        private void Export_Click(object s, RoutedEventArgs e) { AudioFeedbackService.PlayTick(); var dlg = new SaveFileDialog { Filter = "JSON Backup (*.json)|*.json", FileName = $"MouseOrb_Backup_{DateTime.Now:yyyyMMdd}.json" }; if (dlg.ShowDialog() == true) SettingsService.ExportAll(dlg.FileName); }
        private void Import_Click(object s, RoutedEventArgs e) { AudioFeedbackService.PlayTick(); var dlg = new OpenFileDialog { Filter = "JSON Backup (*.json)|*.json" }; if (dlg.ShowDialog() == true && SettingsService.ImportPackageInteractive(dlg.FileName)) { _selectedItem = null; Refresh(); } }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e) { e.Cancel = true; Hide(); base.OnClosing(e); }
    }
}
