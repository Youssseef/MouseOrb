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
using MouseOrb.Settings.Dialogs;
using MouseOrb.UI;

namespace MouseOrb.Settings.Controllers
{
    public sealed class ProfileBarController
    {
        private readonly Panel _host;
        private readonly Border? _addHost;
        private readonly ScrollViewer? _scrollViewer;
        private readonly Action _onProfileChanged;
        private int? _renamingIndex;

        public ProfileBarController(Panel host, Border? addHost, ScrollViewer? scrollViewer, Action onProfileChanged)
        {
            _host = host;
            _addHost = addHost;
            _scrollViewer = scrollViewer;
            _onProfileChanged = onProfileChanged;
        }

        public void Rebuild(Profile? activeProfile)
        {
            _host.Children.Clear();
            var s = SettingsService.Current;

            for (int i = 0; i < s.Profiles.Count; i++)
            {
                var p = s.Profiles[i];
                var idx = i;
                bool isActive = (p == activeProfile);
                bool isRenaming = (_renamingIndex == idx);

                var pill = new Border
                {
                    Height = 30, CornerRadius = new CornerRadius(15), Padding = new Thickness(14, 0, 14, 0),
                    Margin = new Thickness(0, 0, 6, 0), Cursor = isRenaming ? Cursors.IBeam : Cursors.Hand,
                    VerticalAlignment = VerticalAlignment.Center, SnapsToDevicePixels = true, UseLayoutRounding = true,
                    Background = isActive ? new SolidColorBrush(Color.FromArgb(50, 255, 255, 255)) : Brushes.Transparent,
                    BorderBrush = isActive ? new SolidColorBrush(Color.FromArgb(90, 255, 255, 255)) : Brushes.Transparent,
                    BorderThickness = new Thickness(1)
                };

                if (isActive || isRenaming)
                    pill.Loaded += (_, _) => pill.BringIntoView();

                if (!isActive)
                {
                    pill.MouseEnter += (_, _) => { if (idx != _renamingIndex && s.ActiveProfileIndex != idx) { pill.Background = new SolidColorBrush(Color.FromArgb(20, 255, 255, 255)); pill.BorderBrush = new SolidColorBrush(Color.FromArgb(30, 255, 255, 255)); } };
                    pill.MouseLeave += (_, _) => { if (idx != _renamingIndex && s.ActiveProfileIndex != idx) { pill.Background = Brushes.Transparent; pill.BorderBrush = Brushes.Transparent; } };
                }

                var sp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
                sp.Children.Add(new ContentControl { Content = VectorIcons.CreateVectorPath(p.Icon ?? "zap", isActive ? Brushes.White : new SolidColorBrush(Color.FromRgb(148, 163, 184)), 13), Margin = new Thickness(0, 0, 7, 0), VerticalAlignment = VerticalAlignment.Center, IsHitTestVisible = false });

                bool isDefault = (idx == s.DefaultProfileIndex);
                if (isRenaming)
                {
                    var renameTb = new TextBox
                    {
                        Text = p.Name ?? "Workspace", FontSize = 12, FontWeight = FontWeights.SemiBold,
                        Foreground = Brushes.White, Background = new SolidColorBrush(Color.FromArgb(220, 10, 15, 28)),
                        BorderBrush = new SolidColorBrush(Color.FromRgb(34, 211, 238)), BorderThickness = new Thickness(1),
                        Padding = new Thickness(6, 2, 6, 2), MinWidth = 75, MaxWidth = 150, VerticalAlignment = VerticalAlignment.Center
                    };

                    bool committed = false;
                    Window? win = null;
                    MouseButtonEventHandler? globalClick = null;

                    void DetachGlobal()
                    {
                        if (win != null && globalClick != null) { win.PreviewMouseDown -= globalClick; globalClick = null; win = null; }
                    }

                    void Commit(bool immediate = false)
                    {
                        if (committed) return;
                        committed = true;
                        DetachGlobal();
                        _renamingIndex = null;
                        var trimmed = renameTb.Text.Trim();
                        if (!string.IsNullOrEmpty(trimmed) && trimmed != p.Name) { p.Name = trimmed; SettingsService.Save(); }
                        if (immediate) Rebuild(activeProfile);
                        else _host.Dispatcher.BeginInvoke(new Action(() => Rebuild(activeProfile)), System.Windows.Threading.DispatcherPriority.Input);
                    }

                    globalClick = (s, me) =>
                    {
                        if (committed) return;
                        if (renameTb.IsMouseOver || (me.OriginalSource is Visual v && renameTb.IsAncestorOf(v))) return;
                        Commit();
                    };

                    renameTb.Loaded += (_, _) =>
                    {
                        win = Window.GetWindow(renameTb) ?? ResolveOwner();
                        if (win != null && globalClick != null) win.PreviewMouseDown += globalClick;
                        _host.Dispatcher.BeginInvoke(() => { renameTb.Focus(); Keyboard.Focus(renameTb); renameTb.SelectAll(); });
                    };
                    renameTb.Unloaded += (_, _) => { Commit(); DetachGlobal(); };
                    renameTb.MouseLeftButtonDown += (_, me) => me.Handled = true;
                    renameTb.KeyDown += (_, ke) =>
                    {
                        if (ke.Key == Key.Enter) { ke.Handled = true; Commit(true); }
                        else if (ke.Key == Key.Escape) { ke.Handled = true; committed = true; DetachGlobal(); _renamingIndex = null; Rebuild(activeProfile); }
                    };
                    renameTb.LostFocus += (_, _) => Commit();
                    sp.Children.Add(renameTb);
                }
                else
                {
                    string targetInfo = p.TargetApps.Count > 0 ? $" ({p.TargetApps[0]})" : "";
                    sp.Children.Add(new TextBlock { Text = $"{p.Name}{targetInfo}", FontSize = 12, FontWeight = isActive ? FontWeights.SemiBold : FontWeights.Medium, Foreground = isActive ? Brushes.White : new SolidColorBrush(Color.FromRgb(148, 163, 184)), VerticalAlignment = VerticalAlignment.Center, IsHitTestVisible = false });
                    if (isDefault)
                    {
                        var homeBadge = new Border { Margin = new Thickness(5, 0, 0, 0), Padding = new Thickness(4, 1, 4, 1), CornerRadius = new CornerRadius(4), Background = new SolidColorBrush(Color.FromArgb(35, 255, 255, 255)), BorderBrush = new SolidColorBrush(Color.FromArgb(60, 255, 255, 255)), BorderThickness = new Thickness(1), VerticalAlignment = VerticalAlignment.Center, IsHitTestVisible = false, Child = new TextBlock { Text = LocalizationService.Get("DefaultBadge"), FontSize = 7.5, FontWeight = FontWeights.Bold, Foreground = new SolidColorBrush(Color.FromRgb(226, 232, 240)) } };
                        sp.Children.Add(homeBadge);
                    }
                }

                pill.Child = sp;
                string defText = isDefault ? LocalizationService.Get("DefaultPrefix") : "";
                pill.ToolTip = p.TargetApps.Count > 0 ? LocalizationService.Get("WorkspaceAutoLinkTooltip", defText, string.Join(", ", p.TargetApps)) : LocalizationService.Get("WorkspaceTooltip", defText);

                var cm = new ContextMenu { FlowDirection = LocalizationService.CurrentFlowDirection };
                cm.Items.Add(CreateItem(LocalizationService.Get("RenameWorkspace"), "edit", (_, _) => { _renamingIndex = idx; Rebuild(activeProfile); }));
                cm.Items.Add(CreateItem(LocalizationService.Get("ChangeIcon"), "palette", (_, _) => OpenIconPicker(p, activeProfile)));
                if (!isDefault)
                    cm.Items.Add(CreateItem(LocalizationService.Get("SetAsDefault"), "star", (_, _) => { s.DefaultProfileIndex = idx; SettingsService.Save(); AudioFeedbackService.PlayConfirm(); Rebuild(activeProfile); }));
                else
                    cm.Items.Add(CreateItem(LocalizationService.Get("DefaultWorkspaceConfirmed"), "check", null, false));
                cm.Items.Add(CreateItem(LocalizationService.Get("AutoSwitch"), "link", (_, _) => OpenAppPicker(p, activeProfile)));
                if (p.TargetApps.Count > 0)
                    cm.Items.Add(CreateItem(LocalizationService.Get("RemoveAppLink"), "trash", (_, _) => { p.TargetApps.Clear(); SettingsService.Save(); Rebuild(activeProfile); _onProfileChanged(); }));
                cm.Items.Add(CreateItem(LocalizationService.Get("ExportWorkspace", p.Name ?? "Workspace"), "download", (_, _) => ExportSingle(p)));
                cm.Items.Add(CreateItem(LocalizationService.Get("ExportAllWorkspaces"), "save", (_, _) => ExportAll()));
                if (s.Profiles.Count > 1)
                    cm.Items.Add(CreateItem(LocalizationService.Get("DeleteWorkspace", p.Name ?? "Workspace"), "trash", (_, _) => DeleteWorkspace(idx, activeProfile)));
                pill.ContextMenu = cm;

                pill.MouseLeftButtonDown += (_, e) =>
                {
                    if (isRenaming) return;
                    if (e.ClickCount == 2) { e.Handled = true; _renamingIndex = idx; Rebuild(activeProfile); return; }
                    if (s.ActiveProfileIndex != idx) { _renamingIndex = null; s.ActiveProfileIndex = idx; SettingsService.Save(); AudioFeedbackService.PlayTick(); _onProfileChanged(); }
                };

                _host.Children.Add(pill);
            }

            BuildAddButton();
        }

        private static MenuItem CreateItem(string h, string? icon, RoutedEventHandler? c, bool en = true)
        {
            var m = new MenuItem { Header = h, IsEnabled = en };
            if (!string.IsNullOrEmpty(icon))
                m.Icon = new ContentControl { Content = VectorIcons.CreateVectorPath(icon, en ? Brushes.White : new SolidColorBrush(Color.FromRgb(148, 163, 184)), 13), Width = 14, Height = 14, VerticalAlignment = VerticalAlignment.Center };
            if (c != null) m.Click += c;
            return m;
        }
        private static void ExportSingle(Profile p) { var dlg = new SaveFileDialog { Filter = "JSON (*.json)|*.json", FileName = $"{p.Name}.json" }; if (dlg.ShowDialog() == true) SettingsService.ExportProfile(p, dlg.FileName); }
        private static void ExportAll() { var dlg = new SaveFileDialog { Filter = "JSON Backup (*.json)|*.json", FileName = $"MouseOrb_Backup_{DateTime.Now:yyyyMMdd}.json" }; if (dlg.ShowDialog() == true) SettingsService.ExportAll(dlg.FileName); }

        private void BuildAddButton()
        {
            var addBtn = new Border
            {
                Width = 30, Height = 30, CornerRadius = new CornerRadius(15),
                Background = new SolidColorBrush(Color.FromArgb(18, 255, 255, 255)), BorderBrush = new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)),
                BorderThickness = new Thickness(1), Cursor = Cursors.Hand, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0),
                ToolTip = LocalizationService.Get("AddTooltip"), SnapsToDevicePixels = true, UseLayoutRounding = true
            };
            addBtn.Child = new ContentControl { Content = VectorIcons.CreateVectorPath("plus", new SolidColorBrush(Color.FromRgb(148, 163, 184)), 11), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, IsHitTestVisible = false };
            addBtn.MouseEnter += (_, _) => { addBtn.Background = new SolidColorBrush(Color.FromArgb(45, 255, 255, 255)); addBtn.BorderBrush = new SolidColorBrush(Color.FromRgb(34, 211, 238)); };
            addBtn.MouseLeave += (_, _) => { addBtn.Background = new SolidColorBrush(Color.FromArgb(18, 255, 255, 255)); addBtn.BorderBrush = new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)); };

            var cm = new ContextMenu { FlowDirection = LocalizationService.CurrentFlowDirection };
            cm.Items.Add(CreateItem(LocalizationService.Get("NewBlankWorkspace"), "plus", (_, _) => AddBlank()));
            cm.Items.Add(new Separator());
            cm.Items.Add(CreateItem("Template: Dev Hub (VS Code)", "zap", (_, _) => AddProfile(WorkspaceTemplatePresets.CreateDeveloperHub())));
            cm.Items.Add(CreateItem("Template: Designer Hub (Figma)", "desktop", (_, _) => AddProfile(WorkspaceTemplatePresets.CreateDesignerHub())));
            cm.Items.Add(CreateItem("Template: Media & Audio Hub", "mute", (_, _) => AddProfile(WorkspaceTemplatePresets.CreateMediaHub())));
            cm.Items.Add(CreateItem("Template: Web Browser Hub", "globe", (_, _) => AddProfile(WorkspaceTemplatePresets.CreateWebBrowserHub())));

            addBtn.MouseLeftButtonDown += (_, _) => OpenTemplateModal();
            if (_addHost != null) _addHost.Child = addBtn;
            else _host.Children.Add(addBtn);
        }

        private Window? ResolveOwner() => Window.GetWindow(_host) ?? System.Windows.Application.Current.Windows.OfType<SettingsWindow>().FirstOrDefault();
        private void LaunchModal(Window modal) { if (ResolveOwner() is SettingsWindow sw) sw.ShowModal(modal); else { modal.Owner = ResolveOwner(); modal.ShowDialog(); } }

        private void OpenTemplateModal() => LaunchModal(new WorkspaceTemplateModal(p => AddProfile(p)));
        private void OpenAppPicker(Profile p, Profile? activeProfile) => LaunchModal(new AppPickerModal(p, () => { Rebuild(activeProfile); _onProfileChanged(); }));
        private void OpenIconPicker(Profile p, Profile? activeProfile) => LaunchModal(new WorkspaceIconPickerModal(p, () => { Rebuild(activeProfile); _onProfileChanged(); }));

        private void AddProfile(Profile p)
        {
            var s = SettingsService.Current;
            s.Profiles.Add(p);
            s.ActiveProfileIndex = s.Profiles.Count - 1;
            _renamingIndex = s.Profiles.Count - 1;
            SettingsService.Save();
            AudioFeedbackService.PlayConfirm();
            _onProfileChanged();
            _host.Dispatcher.BeginInvoke(() => _scrollViewer?.ScrollToRightEnd());
        }

        private void AddBlank()
        {
            var p = new Profile { Name = "Workspace", Icon = "desktop", ThemeColor = "#22D3EE" };
            p.Items.Add(new OrbMenuItem { Label = "Copy", Icon = "copy", ActionType = ActionType.SystemAction, ActionData = "clipboard_copy", AccentColor = "#22D3EE" });
            p.Items.Add(new OrbMenuItem { Label = "Paste", Icon = "paste", ActionType = ActionType.SystemAction, ActionData = "clipboard_paste", AccentColor = "#6366F1" });
            AddProfile(p);
        }

        private void DeleteWorkspace(int index, Profile? activeProfile)
        {
            var s = SettingsService.Current;
            if (s.Profiles.Count <= 1 || index < 0 || index >= s.Profiles.Count) return;
            var name = s.Profiles[index].Name ?? "Workspace";
            if (MessageBox.Show(LocalizationService.Get("DeleteWorkspaceConfirm", name), LocalizationService.Get("DeleteWorkspaceTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                AudioFeedbackService.PlayTick();
                s.Profiles.RemoveAt(index);
                s.ActiveProfileIndex = Math.Clamp(s.ActiveProfileIndex, 0, s.Profiles.Count - 1);
                s.DefaultProfileIndex = Math.Clamp(s.DefaultProfileIndex, 0, s.Profiles.Count - 1);
                SettingsService.Save();
                _onProfileChanged();
            }
        }
    }
}
