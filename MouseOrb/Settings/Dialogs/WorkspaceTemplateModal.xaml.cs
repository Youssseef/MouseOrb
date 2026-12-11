using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MouseOrb.Models;
using MouseOrb.Services;
using MouseOrb.UI;

namespace MouseOrb.Settings.Dialogs
{
    public partial class WorkspaceTemplateModal : Window
    {
        private readonly Action<Profile> _onInstallProfile;

        public WorkspaceTemplateModal(Action<Profile> onInstallProfile)
        {
            InitializeComponent();
            _onInstallProfile = onInstallProfile;
            FlowDirection = LocalizationService.CurrentFlowDirection;
            Title = TemplatesHeaderTitle.Text = LocalizationService.Get("TemplatesTitle");
            TemplatesHeaderDesc.Text = LocalizationService.Get("TemplatesDesc");
            BlankBtnText.Text = LocalizationService.Get("BlankWorkspaceBtn");
            CancelBtn.Content = LocalizationService.Get("CancelBtn");
            CloseBtn.Content = VectorIcons.CreateVectorPath("close", Brushes.White, 10);
            PlusIconHost.Content = VectorIcons.CreateVectorPath("plus", new SolidColorBrush(Color.FromRgb(34, 211, 238)), 11);

            MouseDown += (_, e) => { if (e.LeftButton == MouseButtonState.Pressed) DragMove(); };
            KeyDown += (_, e) => { if (e.Key == Key.Escape) Close(); };

            PopulateTemplateCards();
        }

        private void PopulateTemplateCards()
        {
            TemplatesGrid.Children.Clear();
            foreach (var template in WorkspaceTemplatePresets.AllTemplates)
            {
                TemplatesGrid.Children.Add(BuildCard(template));
            }
        }

        private Border BuildCard(TemplateDescriptor descriptor)
        {
            var accentColor = (Color)ColorConverter.ConvertFromString(descriptor.ThemeColor);
            var accentBrush = new SolidColorBrush(accentColor);
            var idleBg = new SolidColorBrush(Color.FromArgb(18, 255, 255, 255));
            var hoverBg = new SolidColorBrush(Color.FromArgb(32, 255, 255, 255));
            var idleBorder = new SolidColorBrush(Color.FromArgb(35, 255, 255, 255));
            var hoverBorder = accentBrush;

            var card = new Border
            {
                Background = idleBg,
                BorderBrush = idleBorder,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(14, 12, 14, 12),
                Margin = new Thickness(4),
                Cursor = Cursors.Hand,
                SnapsToDevicePixels = true,
                UseLayoutRounding = true
            };

            var mainPanel = new StackPanel();

            // Row 1: Icon Badge + Name & Apps Pill
            var headerRow = new Grid();
            headerRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            headerRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var iconBadge = new Border
            {
                Width = 32, Height = 32, CornerRadius = new CornerRadius(16),
                Background = new SolidColorBrush(Color.FromArgb(35, accentColor.R, accentColor.G, accentColor.B)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(80, accentColor.R, accentColor.G, accentColor.B)),
                BorderThickness = new Thickness(1),
                Margin = new Thickness(0, 0, 10, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            iconBadge.Child = new ContentControl
            {
                Content = VectorIcons.CreateVectorPath(descriptor.Icon, accentBrush, 14),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                IsHitTestVisible = false
            };
            Grid.SetColumn(iconBadge, 0);
            headerRow.Children.Add(iconBadge);

            var titleStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            titleStack.Children.Add(new TextBlock
            {
                Text = descriptor.Name,
                FontSize = 13.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = Brushes.White
            });
            titleStack.Children.Add(new TextBlock
            {
                Text = descriptor.TargetAppsPreview,
                FontSize = 10,
                Foreground = new SolidColorBrush(Color.FromRgb(148, 163, 184)),
                TextTrimming = TextTrimming.CharacterEllipsis,
                Margin = new Thickness(0, 1, 0, 0)
            });
            Grid.SetColumn(titleStack, 1);
            headerRow.Children.Add(titleStack);
            mainPanel.Children.Add(headerRow);

            // Row 2: Description
            mainPanel.Children.Add(new TextBlock
            {
                Text = descriptor.Description,
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(203, 213, 225)),
                Margin = new Thickness(0, 8, 0, 8),
                TextWrapping = TextWrapping.Wrap,
                Height = 30
            });

            // Row 3: Action Preview Chips (WrapPanel)
            var sampleProfile = descriptor.Factory();
            var chipsHost = new WrapPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 10) };
            foreach (var item in sampleProfile.Items)
            {
                var chip = new Border
                {
                    Background = new SolidColorBrush(Color.FromArgb(20, 255, 255, 255)),
                    BorderBrush = new SolidColorBrush(Color.FromArgb(30, 255, 255, 255)),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(5),
                    Padding = new Thickness(6, 2, 6, 2),
                    Margin = new Thickness(0, 0, 4, 4)
                };
                chip.Child = new TextBlock
                {
                    Text = item.Label,
                    FontSize = 9.5,
                    FontWeight = FontWeights.Medium,
                    Foreground = new SolidColorBrush(Color.FromRgb(226, 232, 240)),
                    IsHitTestVisible = false
                };
                chipsHost.Children.Add(chip);
            }
            mainPanel.Children.Add(chipsHost);

            // Row 4: Install CTA Button
            var ctaBtn = new Border
            {
                Height = 28,
                CornerRadius = new CornerRadius(7),
                Background = new SolidColorBrush(Color.FromArgb(25, accentColor.R, accentColor.G, accentColor.B)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(70, accentColor.R, accentColor.G, accentColor.B)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10, 0, 10, 0),
                HorizontalAlignment = HorizontalAlignment.Right
            };
            var ctaPanel = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            ctaPanel.Children.Add(new TextBlock
            {
                Text = LocalizationService.Get("InstallFleet"),
                FontSize = 10.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = accentBrush,
                Margin = new Thickness(0, 0, 6, 0)
            });
            ctaPanel.Children.Add(new ContentControl
            {
                Content = VectorIcons.CreateVectorPath(LocalizationService.IsArabic ? "arrow_left" : "arrow_right", accentBrush, 9),
                VerticalAlignment = VerticalAlignment.Center,
                IsHitTestVisible = false
            });
            ctaBtn.Child = ctaPanel;
            mainPanel.Children.Add(ctaBtn);

            card.Child = mainPanel;

            // Hover & Click Interactions
            card.MouseEnter += (_, _) =>
            {
                card.Background = hoverBg;
                card.BorderBrush = hoverBorder;
            };
            card.MouseLeave += (_, _) =>
            {
                card.Background = idleBg;
                card.BorderBrush = idleBorder;
            };
            card.MouseLeftButtonDown += (_, _) =>
            {
                AudioFeedbackService.PlayConfirm();
                _onInstallProfile(descriptor.Factory());
                Close();
            };

            return card;
        }

        private void BlankBtn_Click(object sender, RoutedEventArgs e)
        {
            AudioFeedbackService.PlayConfirm();
            _onInstallProfile(WorkspaceTemplatePresets.CreateBlankWorkspace());
            Close();
        }

        private void CloseBtn_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
