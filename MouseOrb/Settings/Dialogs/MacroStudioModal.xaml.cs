using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MouseOrb.Core;
using MouseOrb.Models;
using MouseOrb.Services;
using MouseOrb.UI;

namespace MouseOrb.Settings.Dialogs
{
    public partial class MacroStudioModal : Window
    {
        private CustomMacroDefinition? _selectedMacro;
        private bool _isRecording;
        private readonly Action _onSaved;

        public MacroStudioModal(Action onSaved)
        {
            InitializeComponent();
            _onSaved = onSaved;
            FlowDirection = LocalizationService.CurrentFlowDirection;
            ApplyLocalization();
            EnsureDefaultMacro();
            RebuildMacroList();
            SelectMacro(SettingsService.Current.Macros.FirstOrDefault());
            PreviewKeyDown += MacroStudioModal_PreviewKeyDown;
        }

        private void ApplyLocalization()
        {
            Title = MacroStudioHeaderTitle.Text = LocalizationService.Get("MacroStudioTitle");
            MacroStudioHeaderDesc.Text = LocalizationService.Get("MacroStudioDesc");
            SavedMacrosTitle.Text = LocalizationService.Get("SavedMacros");
            NewMacroBtnText.Text = LocalizationService.Get("NewMacro");
            MacroNameLabel.Text = LocalizationService.Get("MacroName");
            RecordBtnText.Text = LocalizationService.Get("RecordKeys");
            AddManualStepsLabel.Text = LocalizationService.Get("AddManualSteps");
            StepKeyBtnText.Text = LocalizationService.Get("StepKey");
            StepDelayBtnText.Text = LocalizationService.Get("StepDelay");
            StepTextBtnText.Text = LocalizationService.Get("StepTypeText");
            TimelineSequenceLabel.Text = LocalizationService.Get("TimelineSequence");
            AssignToWorkspaceBtnText.Text = LocalizationService.Get("AddToWorkspace");
            DoneCloseBtn.Content = LocalizationService.Get("DoneButton");
            MacroNameTb.TextAlignment = LocalizationService.IsArabic ? TextAlignment.Right : TextAlignment.Left;
        }

        private void EnsureDefaultMacro()
        {
            var s = SettingsService.Current;
            if (s.Macros.Count > 0) return;
            s.Macros.Add(new CustomMacroDefinition { Name = "Copy & Paste Clipboard", Steps = { new() { Type = MacroStepType.Key, Value = "Ctrl+C" }, new() { Type = MacroStepType.Delay, Value = "150" }, new() { Type = MacroStepType.Key, Value = "Ctrl+V" } } });
            SettingsService.Save();
        }

        private void RebuildMacroList()
        {
            MacroListHost.Children.Clear();
            var macros = SettingsService.Current.Macros;
            if (macros.Count == 0)
            {
                MacroListHost.Children.Add(new Border
                {
                    Background = new SolidColorBrush(Color.FromArgb(10, 255, 255, 255)), CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(10, 16, 10, 16),
                    Child = new TextBlock { Text = LocalizationService.Get("NoSavedMacros"), FontSize = 9.5, Foreground = new SolidColorBrush(Color.FromRgb(148, 163, 184)), TextAlignment = TextAlignment.Center, LineHeight = 15 }
                });
                return;
            }

            foreach (var m in macros)
            {
                bool isSelected = (m == _selectedMacro);
                var card = new Border { Background = isSelected ? new SolidColorBrush(Color.FromArgb(40, 245, 158, 11)) : new SolidColorBrush(Color.FromArgb(15, 255, 255, 255)), BorderBrush = isSelected ? new SolidColorBrush(Color.FromRgb(245, 158, 11)) : Brushes.Transparent, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(8, 6, 8, 6), Margin = new Thickness(0, 0, 0, 4), Cursor = Cursors.Hand };
                var grid = new Grid();
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var sp = new StackPanel();
                sp.Children.Add(new TextBlock { Text = m.Name, FontSize = 11, FontWeight = FontWeights.SemiBold, Foreground = Brushes.White, TextTrimming = TextTrimming.CharacterEllipsis });
                sp.Children.Add(new TextBlock { Text = LocalizationService.Get("StepsConfigured", m.Steps.Count), FontSize = 9.5, Foreground = new SolidColorBrush(Color.FromRgb(148, 163, 184)) });
                Grid.SetColumn(sp, 0);

                var delBtn = new Button { Content = VectorIcons.CreateVectorPath("close", new SolidColorBrush(Color.FromArgb(160, 251, 113, 133)), 8), Style = (Style)FindResource("VisionWinBtn"), Width = 20, Height = 20, ToolTip = "Delete this macro", VerticalAlignment = VerticalAlignment.Center, Visibility = isSelected ? Visibility.Visible : Visibility.Collapsed };
                delBtn.MouseEnter += (_, _) => { if (delBtn.Content is System.Windows.Shapes.Shape s) s.Stroke = Brushes.White; };
                delBtn.MouseLeave += (_, _) => { if (delBtn.Content is System.Windows.Shapes.Shape s) s.Stroke = new SolidColorBrush(Color.FromArgb(160, 251, 113, 133)); };
                delBtn.Click += (_, e) => { e.Handled = true; DeleteMacro(m); };
                Grid.SetColumn(delBtn, 1);

                grid.Children.Add(sp); grid.Children.Add(delBtn);
                card.Child = grid;
                card.MouseLeftButtonDown += (_, _) => { AudioFeedbackService.PlayTick(); SelectMacro(m); };
                MacroListHost.Children.Add(card);
            }
        }

        private void SelectMacro(CustomMacroDefinition? macro)
        {
            _selectedMacro = macro;
            StopRecording();
            RebuildMacroList();
            if (_selectedMacro != null) { MacroNameTb.Text = _selectedMacro.Name; MacroNameTb.IsEnabled = true; RecordBtn.IsEnabled = true; RebuildStepList(); }
            else { MacroNameTb.Text = ""; MacroNameTb.IsEnabled = false; RecordBtn.IsEnabled = false; StepListHost.Children.Clear(); }
        }

        private void RebuildStepList()
        {
            StepListHost.Children.Clear();
            if (_selectedMacro == null) return;
            for (int i = 0; i < _selectedMacro.Steps.Count; i++)
            {
                var step = _selectedMacro.Steps[i]; int idx = i;
                var card = new Border { Background = new SolidColorBrush(Color.FromArgb(140, 15, 23, 42)), BorderBrush = new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(8, 4, 8, 4), Margin = new Thickness(0, 0, 0, 4) };
                var grid = new Grid();
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                Color tagColor = step.Type switch { MacroStepType.Key => Color.FromRgb(34, 211, 238), MacroStepType.Delay => Color.FromRgb(245, 158, 11), _ => Color.FromRgb(16, 185, 129) };
                string tagText = step.Type switch { MacroStepType.Key => "KEY", MacroStepType.Delay => "WAIT", _ => "TEXT" };

                var badge = new Border { Background = new SolidColorBrush(Color.FromArgb(40, tagColor.R, tagColor.G, tagColor.B)), CornerRadius = new CornerRadius(4), Padding = new Thickness(5, 2, 5, 2), Margin = new Thickness(0, 0, 8, 0), Child = new TextBlock { Text = $"{idx + 1}. {tagText}", FontSize = 9, FontWeight = FontWeights.Bold, Foreground = new SolidColorBrush(tagColor) } };
                Grid.SetColumn(badge, 0);

                var tb = new TextBox { Text = step.Value, Background = Brushes.Transparent, Foreground = Brushes.White, BorderThickness = new Thickness(0), FontSize = 11, VerticalAlignment = VerticalAlignment.Center };
                tb.TextChanged += (_, _) => { step.Value = tb.Text; SettingsService.Save(); };
                Grid.SetColumn(tb, 1);

                var delBtn = new Button { Content = VectorIcons.CreateVectorPath("close", Brushes.White, 8), Style = (Style)FindResource("VisionWinBtn"), Width = 18, Height = 18 };
                delBtn.Click += (_, _) => { AudioFeedbackService.PlayTick(); _selectedMacro.Steps.RemoveAt(idx); SettingsService.Save(); RebuildStepList(); RebuildMacroList(); };
                Grid.SetColumn(delBtn, 2);

                grid.Children.Add(badge); grid.Children.Add(tb); grid.Children.Add(delBtn);
                card.Child = grid; StepListHost.Children.Add(card);
            }
        }

        private void MacroStudioModal_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (!_isRecording || _selectedMacro == null) return;
            if (e.Key is Key.LeftCtrl or Key.RightCtrl or Key.LeftAlt or Key.RightAlt or Key.LeftShift or Key.RightShift or Key.LWin or Key.RWin) return;
            e.Handled = true;
            string mods = "";
            if ((Keyboard.Modifiers & ModifierKeys.Control) != 0) mods += "Ctrl+";
            if ((Keyboard.Modifiers & ModifierKeys.Shift) != 0) mods += "Shift+";
            if ((Keyboard.Modifiers & ModifierKeys.Alt) != 0) mods += "Alt+";
            if ((Keyboard.Modifiers & ModifierKeys.Windows) != 0) mods += "Win+";

            AudioFeedbackService.PlayTick();
            _selectedMacro.Steps.Add(new MacroStep { Type = MacroStepType.Key, Value = $"{mods}{e.Key}" });
            SettingsService.Save();
            RebuildStepList();
            RebuildMacroList();
        }

        private void RecordBtn_Click(object sender, RoutedEventArgs e)
        {
            AudioFeedbackService.PlayTick();
            if (_isRecording) StopRecording(); else StartRecording();
        }

        private void StartRecording()
        {
            _isRecording = true;
            RecordIconHost.Content = VectorIcons.CreateVectorPath("stop", Brushes.Red, 11);
            RecordBtnText.Text = LocalizationService.Get("StopRecording");
            RecordBtn.Background = new SolidColorBrush(Color.FromArgb(50, 239, 68, 68));
            RecordBtn.BorderBrush = Brushes.Red;
        }

        private void StopRecording()
        {
            _isRecording = false;
            RecordIconHost.Content = VectorIcons.CreateVectorPath("circle", new SolidColorBrush(Color.FromRgb(245, 158, 11)), 11);
            RecordBtnText.Text = LocalizationService.Get("RecordKeys");
            RecordBtn.Background = new SolidColorBrush(Color.FromArgb(30, 245, 158, 11));
            RecordBtn.BorderBrush = new SolidColorBrush(Color.FromRgb(245, 158, 11));
        }

        private void AddKey_Click(object sender, RoutedEventArgs e) { AudioFeedbackService.PlayTick(); AddStep(MacroStepType.Key, "Enter"); }
        private void AddDelay_Click(object sender, RoutedEventArgs e) { AudioFeedbackService.PlayTick(); AddStep(MacroStepType.Delay, "150"); }
        private void AddText_Click(object sender, RoutedEventArgs e) { AudioFeedbackService.PlayTick(); AddStep(MacroStepType.Text, "text"); }

        private void AddStep(MacroStepType type, string val)
        {
            if (_selectedMacro == null) return;
            _selectedMacro.Steps.Add(new MacroStep { Type = type, Value = val });
            SettingsService.Save();
            RebuildStepList();
            RebuildMacroList();
        }

        private void NewMacroBtn_Click(object sender, RoutedEventArgs e)
        {
            AudioFeedbackService.PlayConfirm();
            var m = new CustomMacroDefinition { Name = $"Macro {SettingsService.Current.Macros.Count + 1}" };
            m.Steps.Add(new MacroStep { Type = MacroStepType.Key, Value = "Ctrl+C" });
            SettingsService.Current.Macros.Add(m);
            SettingsService.Save();
            SelectMacro(m);
        }

        private void DeleteMacro(CustomMacroDefinition m)
        {
            var res = MessageBox.Show(LocalizationService.Get("DeleteMacroConfirm", m.Name), LocalizationService.Get("DeleteMacroTitle"), MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (res != MessageBoxResult.Yes) return;
            AudioFeedbackService.PlayTick();
            SettingsService.Current.Macros.Remove(m);
            SettingsService.Save();
            SelectMacro(SettingsService.Current.Macros.FirstOrDefault());
        }

        private void MacroNameTb_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_selectedMacro != null && !string.IsNullOrWhiteSpace(MacroNameTb.Text))
            {
                _selectedMacro.Name = MacroNameTb.Text.Trim();
                SettingsService.Save();
                RebuildMacroList();
            }
        }

        private void AssignToWorkspaceBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedMacro == null) return;
            var s = SettingsService.Current;
            var prof = s.Profiles.ElementAtOrDefault(s.ActiveProfileIndex) ?? s.Profiles.FirstOrDefault();
            if (prof == null) return;

            int maxCap = prof.DualOrbitEnabled ? 16 : 8;
            if (prof.Items.Count >= maxCap)
            {
                MessageBox.Show(LocalizationService.Get("WorkspaceFullMessage", maxCap), LocalizationService.Get("WorkspaceFullTitle"), MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            AudioFeedbackService.PlayConfirm();
            prof.Items.Add(new OrbMenuItem { Label = _selectedMacro.Name, ActionType = ActionType.MacroSimple, ActionData = MacroExecutor.SerializeSteps(_selectedMacro.Steps), Icon = "zap", AccentColor = "#F59E0B", Category = "MACRO" });
            SettingsService.Save();
            _onSaved();
            MessageBox.Show(LocalizationService.Get("MacroAssignedMessage", _selectedMacro.Name), LocalizationService.Get("MacroAssignedTitle"), MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void CloseModalBtn_Click(object sender, RoutedEventArgs e) { AudioFeedbackService.PlayTick(); _onSaved(); Close(); }
    }
}
