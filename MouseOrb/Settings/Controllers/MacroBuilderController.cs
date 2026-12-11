using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MouseOrb.Core;
using MouseOrb.Models;
using MouseOrb.UI;

namespace MouseOrb.Settings.Controllers
{
    public sealed class MacroBuilderController
    {
        private readonly StackPanel _container;
        private readonly OrbMenuItem _item;
        private readonly Action _onChanged;
        private List<MacroStep> _steps;

        public MacroBuilderController(StackPanel container, OrbMenuItem item, Action onChanged)
        {
            _container = container;
            _item = item;
            _onChanged = onChanged;
            _steps = MacroExecutor.ParseSteps(item.ActionData ?? "");
            if (_steps.Count == 0)
            {
                _steps.Add(new MacroStep { Type = MacroStepType.Key, Value = "Ctrl+C" });
                Commit();
            }
        }

        public void BuildUi()
        {
            _container.Children.Clear();

            var header = new TextBlock
            {
                Text = Services.LocalizationService.Get("TimelineSequence"),
                FontSize = 9.5,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(34, 211, 238)),
                Margin = new Thickness(0, 4, 0, 6)
            };
            _container.Children.Add(header);

            for (int i = 0; i < _steps.Count; i++)
            {
                var step = _steps[i];
                int idx = i;
                _container.Children.Add(BuildStepCard(step, idx));
            }

            // Quick Add Toolbar
            var btnRow = new WrapPanel { Margin = new Thickness(0, 8, 0, 10) };
            btnRow.Children.Add(CreateAddBtn(Services.LocalizationService.Get("StepKey"), "keyboard", "#22D3EE", () =>
            {
                _steps.Add(new MacroStep { Type = MacroStepType.Key, Value = "Ctrl+V" });
                Commit();
                BuildUi();
            }));
            btnRow.Children.Add(CreateAddBtn(Services.LocalizationService.Get("StepDelay"), "timer", "#F59E0B", () =>
            {
                _steps.Add(new MacroStep { Type = MacroStepType.Delay, Value = "150" });
                Commit();
                BuildUi();
            }));
            btnRow.Children.Add(CreateAddBtn(Services.LocalizationService.Get("StepTypeText"), "type", "#10B981", () =>
            {
                _steps.Add(new MacroStep { Type = MacroStepType.Text, Value = "snippet" });
                Commit();
                BuildUi();
            }));
            _container.Children.Add(btnRow);
        }

        private Border BuildStepCard(MacroStep step, int index)
        {
            var card = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(140, 15, 23, 42)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(50, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(8, 5, 8, 5),
                Margin = new Thickness(0, 0, 0, 5)
            };

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // Step Badge
            string tagText = step.Type switch { MacroStepType.Key => "KEY", MacroStepType.Delay => "WAIT", _ => "TEXT" };
            Color tagColor = step.Type switch { MacroStepType.Key => Color.FromRgb(34, 211, 238), MacroStepType.Delay => Color.FromRgb(245, 158, 11), _ => Color.FromRgb(16, 185, 129) };

            var badge = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(40, tagColor.R, tagColor.G, tagColor.B)),
                CornerRadius = new CornerRadius(4),
                Padding = new Thickness(5, 2, 5, 2),
                Margin = new Thickness(0, 0, 8, 0),
                VerticalAlignment = VerticalAlignment.Center,
                Child = new TextBlock
                {
                    Text = $"{index + 1}. {tagText}",
                    FontSize = 9,
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush(tagColor)
                }
            };
            Grid.SetColumn(badge, 0);

            // Step Value Input
            var tb = new TextBox
            {
                Text = step.Value,
                Background = Brushes.Transparent,
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                FontSize = 11,
                VerticalAlignment = VerticalAlignment.Center
            };
            tb.TextChanged += (_, _) =>
            {
                step.Value = tb.Text;
                Commit();
            };
            Grid.SetColumn(tb, 1);

            // Delete Step Button
            var delBtn = new Button
            {
                Content = VectorIcons.CreateVectorPath("close", new SolidColorBrush(Color.FromRgb(148, 163, 184)), 9),
                Style = (Style)_container.FindResource("VisionWinBtn"),
                Width = 20,
                Height = 20,
                Cursor = Cursors.Hand
            };
            delBtn.Click += (_, _) =>
            {
                _steps.RemoveAt(index);
                Commit();
                BuildUi();
            };
            Grid.SetColumn(delBtn, 2);

            grid.Children.Add(badge);
            grid.Children.Add(tb);
            grid.Children.Add(delBtn);
            card.Child = grid;
            return card;
        }

        private Button CreateAddBtn(string label, string iconKey, string hexColor, Action onClick)
        {
            var c = (Color)ColorConverter.ConvertFromString(hexColor);
            var sp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            sp.Children.Add(VectorIcons.CreateVectorPath(iconKey, new SolidColorBrush(c), 10));
            sp.Children.Add(new TextBlock { Text = label, FontSize = 9.5, FontWeight = FontWeights.SemiBold, Foreground = new SolidColorBrush(c), Margin = new Thickness(4, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center });

            var btn = new Button
            {
                Content = sp,
                Style = (Style)_container.FindResource("VisionPillBtn"),
                Padding = new Thickness(8, 3, 8, 3),
                Margin = new Thickness(0, 0, 5, 0),
                Background = new SolidColorBrush(Color.FromArgb(30, c.R, c.G, c.B)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(80, c.R, c.G, c.B))
            };
            btn.Click += (_, _) => onClick();
            return btn;
        }

        private void Commit()
        {
            _item.ActionData = MacroExecutor.SerializeSteps(_steps);
            _onChanged();
        }
    }
}
