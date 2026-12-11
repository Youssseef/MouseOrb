using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
using MouseOrb.Models;
using MouseOrb.Services;
using MouseOrb.UI;

namespace MouseOrb.Settings.Controllers
{
    public sealed class SectorInspectorController
    {
        private readonly StackPanel _panel;
        private readonly Action _onChanged;
        private readonly Action _onClose;

        private record ActionTypeOption(ActionType Type, string DisplayName);
        private static ActionTypeOption[] GetActionOptions() => new[]
        {
            new ActionTypeOption(ActionType.SystemAction, LocalizationService.Get("SystemShortcut")),
            new ActionTypeOption(ActionType.MacroSimple, LocalizationService.Get("CustomMacro")),
            new ActionTypeOption(ActionType.KeyboardShortcut, LocalizationService.Get("ExecuteShortcut")),
            new ActionTypeOption(ActionType.OpenApp, LocalizationService.Get("LaunchApp")),
            new ActionTypeOption(ActionType.OpenFile, LocalizationService.Get("OpenFileFolder")),
            new ActionTypeOption(ActionType.OpenFolder, LocalizationService.Get("OpenFolder"))
        };

        private readonly Action<OrbMenuItem>? _onDelete;

        public SectorInspectorController(StackPanel panel, Action onChanged, Action onClose, Action<OrbMenuItem>? onDelete = null)
        {
            _panel = panel;
            _onChanged = onChanged;
            _onClose = onClose;
            _onDelete = onDelete;
        }

        public void Build(OrbMenuItem item, Profile activeProfile)
        {
            _panel.Children.Clear();

            // 1. Header with Close
            var header = new Grid { Margin = new Thickness(0, 0, 0, 10) };
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var titleTb = new TextBlock { Text = LocalizationService.Get("InspectorTitle"), FontSize = 10, FontWeight = FontWeights.Bold, Foreground = new SolidColorBrush(Color.FromRgb(34, 211, 238)), VerticalAlignment = VerticalAlignment.Center };
            var closeBtn = new Button { Content = VectorIcons.CreateVectorPath("close", Brushes.White, 10), Style = (Style)_panel.FindResource("VisionWinBtn"), Width = 24, Height = 24 };
            closeBtn.Click += (_, _) => { AudioFeedbackService.PlayTick(); _onClose(); };
            Grid.SetColumn(titleTb, 0); Grid.SetColumn(closeBtn, 1);
            header.Children.Add(titleTb); header.Children.Add(closeBtn);
            _panel.Children.Add(header);

            // 2. Label Text (Category tag is derived automatically)
            AddField(LocalizationService.Get("ActionLabel"), item.Label, v => { item.Label = v; _onChanged(); });
            AddOrbitTierSelector(item, activeProfile);

            // 3. Action Type Dropdown
            AddLabel(LocalizationService.Get("ActionType"));
            var opts = GetActionOptions();
            var actionCombo = new ComboBox
            {
                Height = 32.0, Margin = new Thickness(0, 3, 0, 8), Style = (Style)_panel.FindResource("VisionComboBox"),
                DisplayMemberPath = nameof(ActionTypeOption.DisplayName), ItemsSource = opts,
                SelectedItem = opts.FirstOrDefault(o => o.Type == item.ActionType) ?? opts[0]
            };
            actionCombo.SelectionChanged += (_, _) =>
            {
                if (actionCombo.SelectedItem is ActionTypeOption opt && opt.Type != item.ActionType)
                {
                    AudioFeedbackService.PlayTick();
                    item.ActionType = opt.Type;
                    item.Category = opt.Type switch
                    {
                        ActionType.MacroSimple => "MACRO",
                        ActionType.KeyboardShortcut => "SHORTCUT",
                        ActionType.OpenApp => "APPLICATION",
                        ActionType.OpenFile => "DOCUMENT",
                        ActionType.OpenFolder => "FOLDER",
                        _ => "SYSTEM"
                    };
                    if (opt.Type == ActionType.MacroSimple && string.IsNullOrEmpty(item.ActionData))
                        item.ActionData = "[]";
                    _onChanged();
                    Build(item, activeProfile);
                }
            };
            _panel.Children.Add(actionCombo);

            // 4. Action Specific Form / Macro Builder
            if (item.ActionType == ActionType.MacroSimple)
            {
                var banner = new Border
                {
                    Background = new SolidColorBrush(Color.FromArgb(28, 245, 158, 11)),
                    BorderBrush = new SolidColorBrush(Color.FromArgb(90, 245, 158, 11)),
                    BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(10, 6, 10, 6), Margin = new Thickness(0, 2, 0, 8)
                };
                var bHeader = new StackPanel { Orientation = Orientation.Horizontal };
                bHeader.Children.Add(VectorIcons.CreateVectorPath("zap", new SolidColorBrush(Color.FromRgb(245, 158, 11)), 12));
                bHeader.Children.Add(new TextBlock { Text = " " + LocalizationService.Get("MacroBuilderTitle"), FontSize = 10, FontWeight = FontWeights.Bold, Foreground = new SolidColorBrush(Color.FromRgb(245, 158, 11)), Margin = new Thickness(6, 0, 0, 0) });
                banner.Child = bHeader; _panel.Children.Add(banner);

                var libraryMacros = SettingsService.Current.Macros;
                if (libraryMacros?.Count > 0)
                {
                    AddLabel(LocalizationService.Get("LoadMacroLibrary"));
                    var libCombo = new ComboBox { Height = 32.0, Margin = new Thickness(0, 3, 0, 8), Style = (Style)_panel.FindResource("VisionComboBox"), DisplayMemberPath = nameof(CustomMacroDefinition.Name), ItemsSource = libraryMacros };
                    libCombo.SelectionChanged += (_, _) => { if (libCombo.SelectedItem is CustomMacroDefinition sel) { item.ActionData = Core.MacroExecutor.SerializeSteps(sel.Steps); _onChanged(); Build(item, activeProfile); } };
                    _panel.Children.Add(libCombo);
                }

                var macroHost = new StackPanel { Margin = new Thickness(0, 0, 0, 8) };
                var macroCtrl = new MacroBuilderController(macroHost, item, _onChanged);
                macroCtrl.BuildUi();
                _panel.Children.Add(macroHost);
            }
            else if (item.ActionType == ActionType.SystemAction)
            {
                InspectorPickers.BuildCategorizedSystemActionPicker(_panel, item, _onChanged, () => Build(item, activeProfile));
            }
            else if (item.ActionType is ActionType.OpenApp or ActionType.OpenFile or ActionType.OpenFolder)
            {
                AddLabel(LocalizationService.Get("TargetPathLabel"));
                var pathGrid = new Grid { Margin = new Thickness(0, 3, 0, 8) };
                pathGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                pathGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(6) });
                pathGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var pathBox = new Border
                {
                    Background = new SolidColorBrush(Color.FromArgb(160, 15, 23, 42)),
                    BorderThickness = new Thickness(1), BorderBrush = new SolidColorBrush(Color.FromArgb(60, 255, 255, 255)),
                    CornerRadius = new CornerRadius(8), Height = 32.0, Padding = new Thickness(10, 0, 10, 0)
                };
                var pathTb = new TextBox
                {
                    Text = item.ActionData ?? "", Background = Brushes.Transparent, Foreground = Brushes.White,
                    BorderThickness = new Thickness(0), FontSize = 11, VerticalAlignment = VerticalAlignment.Center,
                    TextAlignment = LocalizationService.IsArabic ? TextAlignment.Right : TextAlignment.Left
                };
                pathTb.TextChanged += (_, _) => { item.ActionData = pathTb.Text; _onChanged(); };
                pathBox.Child = pathTb;
                Grid.SetColumn(pathBox, 0);

                var browseBtn = new Button { Content = LocalizationService.Get("Browse"), Style = (Style)_panel.FindResource("VisionActionBtn"), Height = 32.0, Padding = new Thickness(12, 0, 12, 0), FontSize = 10.5 };
                browseBtn.Click += (_, _) =>
                {
                    var dlg = new OpenFileDialog { Filter = "All Files (*.*)|*.*|Executables (*.exe)|*.exe" };
                    if (dlg.ShowDialog() == true) { pathTb.Text = dlg.FileName; item.ActionData = dlg.FileName; _onChanged(); }
                };
                Grid.SetColumn(browseBtn, 2);
                pathGrid.Children.Add(pathBox);
                pathGrid.Children.Add(browseBtn);
                _panel.Children.Add(pathGrid);
            }
            else
            {
                AddField(LocalizationService.Get("KeyShortcut"), item.ActionData ?? "", v => { item.ActionData = v; _onChanged(); });
            }

            // 5. Pickers (Icons and Colors)
            InspectorPickers.BuildIconGrid(_panel, item, _onChanged, () => Build(item, activeProfile));
            InspectorPickers.BuildColorSwatches(_panel, item, _onChanged, () => Build(item, activeProfile));

            // 6. Action Buttons (Save, Add New, Delete)
            var saveBtn = new Button
            {
                Content = LocalizationService.Get("SaveApplySector"), Style = (Style)_panel.FindResource("VisionActionBtn"),
                Background = new SolidColorBrush(Color.FromArgb(40, 34, 211, 238)), BorderBrush = new SolidColorBrush(Color.FromRgb(34, 211, 238)),
                Foreground = new SolidColorBrush(Color.FromRgb(34, 211, 238)), Margin = new Thickness(0, 4, 0, 5)
            };
            saveBtn.Click += (_, _) => { AudioFeedbackService.PlayConfirm(); SettingsService.Save(); _onClose(); };
            _panel.Children.Add(saveBtn);

            if (activeProfile.Items.Count > 1)
            {
                var delBtn = new Button
                {
                    Content = LocalizationService.Get("DeleteSpoke"), Style = (Style)_panel.FindResource("VisionActionBtn"),
                    Background = new SolidColorBrush(Color.FromArgb(20, 244, 63, 94)), BorderBrush = new SolidColorBrush(Color.FromArgb(60, 244, 63, 94)),
                    Foreground = new SolidColorBrush(Color.FromRgb(251, 113, 133)), Margin = new Thickness(0, 0, 0, 5)
                };
                delBtn.Click += (_, _) =>
                {
                    AudioFeedbackService.PlayTick();
                    if (_onDelete != null) _onDelete(item);
                    else { activeProfile.Items.Remove(item); SettingsService.Save(); _onChanged(); _onClose(); }
                };
                _panel.Children.Add(delBtn);
            }
        }

        private void AddOrbitTierSelector(OrbMenuItem item, Profile activeProfile)
        {
            if (!activeProfile.DualOrbitEnabled) return;
            int idx = activeProfile.Items.IndexOf(item);
            if (idx < 0) return;
            bool isOuter = idx >= 8;

            AddLabel(isOuter ? LocalizationService.Get("RingOuterSlot", idx - 7) : LocalizationService.Get("RingInnerSlot", idx + 1));
            if (!isOuter && activeProfile.Items.Count < 8)
            {
                _panel.Children.Add(new TextBlock { Text = LocalizationService.Get("OuterRingLockedDesc"), FontSize = 9.5, Foreground = new SolidColorBrush(Color.FromArgb(140, 148, 163, 184)), Margin = new Thickness(0, 2, 0, 8) });
                return;
            }

            var btn = new Button
            {
                Content = isOuter ? LocalizationService.Get("SwapInnerRing") : LocalizationService.Get("SwapOuterRing"),
                Style = (Style)_panel.FindResource("VisionPillBtn"), Height = 30, FontSize = 10.5, Margin = new Thickness(0, 3, 0, 8),
                Background = new SolidColorBrush(Color.FromArgb(28, (byte)(isOuter ? 34 : 168), (byte)(isOuter ? 211 : 85), (byte)(isOuter ? 238 : 247))),
                BorderBrush = new SolidColorBrush(Color.FromArgb(90, (byte)(isOuter ? 34 : 168), (byte)(isOuter ? 211 : 85), (byte)(isOuter ? 238 : 247))),
                Foreground = new SolidColorBrush(isOuter ? Color.FromRgb(34, 211, 238) : Color.FromRgb(192, 132, 252))
            };
            btn.Click += (_, _) =>
            {
                AudioFeedbackService.PlayTick();
                int swapIdx = isOuter ? 7 : 8;
                if (swapIdx < activeProfile.Items.Count)
                {
                    var target = activeProfile.Items[swapIdx];
                    activeProfile.Items[idx] = target;
                    activeProfile.Items[swapIdx] = item;
                    SettingsService.Save();
                    _onChanged();
                    Build(item, activeProfile);
                }
            };
            _panel.Children.Add(btn);
        }

        private void AddLabel(string text) =>
            _panel.Children.Add(new TextBlock { Text = text, FontSize = 10, FontWeight = FontWeights.SemiBold, Foreground = new SolidColorBrush(Color.FromArgb(200, 226, 232, 240)), Margin = new Thickness(0, 4, 0, 0) });
        private void AddField(string label, string? value, Action<string> onChange)
        {
            AddLabel(label);
            var tb = new TextBox { Text = value ?? "", Background = Brushes.Transparent, Foreground = Brushes.White, BorderThickness = new Thickness(0), FontSize = 11.5, VerticalAlignment = VerticalAlignment.Center, TextAlignment = LocalizationService.IsArabic ? TextAlignment.Right : TextAlignment.Left };
            tb.TextChanged += (_, _) => onChange(tb.Text);
            _panel.Children.Add(new Border { Background = new SolidColorBrush(Color.FromArgb(160, 15, 23, 42)), BorderThickness = new Thickness(1), BorderBrush = new SolidColorBrush(Color.FromArgb(60, 255, 255, 255)), CornerRadius = new CornerRadius(8), Height = 32.0, Padding = new Thickness(10, 0, 10, 0), Margin = new Thickness(0, 2, 0, 6), Child = tb });
        }
    }
}
