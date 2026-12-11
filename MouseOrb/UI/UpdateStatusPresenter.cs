using System;
using System.Windows.Controls;
using System.Windows.Media;
using MouseOrb.Services;

namespace MouseOrb.UI
{
    public static class UpdateStatusPresenter
    {
        private static readonly SolidColorBrush EmeraldBrush = new(Color.FromRgb(52, 211, 153));
        private static readonly SolidColorBrush EmeraldBg = new(Color.FromArgb(32, 52, 211, 153));
        private static readonly SolidColorBrush EmeraldBorder = new(Color.FromArgb(140, 52, 211, 153));

        private static readonly SolidColorBrush CyanBrush = new(Color.FromRgb(34, 211, 238));
        private static readonly SolidColorBrush CyanBg = new(Color.FromArgb(28, 34, 211, 238));
        private static readonly SolidColorBrush CyanBorder = new(Color.FromArgb(100, 34, 211, 238));
        private static readonly SolidColorBrush CyanStrongBg = new(Color.FromArgb(90, 6, 182, 212));

        private static readonly SolidColorBrush RoseBrush = new(Color.FromRgb(251, 113, 133));
        private static readonly SolidColorBrush RoseBg = new(Color.FromArgb(32, 244, 63, 94));
        private static readonly SolidColorBrush RoseBorder = new(Color.FromArgb(120, 244, 63, 94));

        public static void SetIdle(Button btn, ContentControl iconHost, TextBlock label) =>
            ApplyNeutral(btn, iconHost, label, "refresh", LocalizationService.Get("CheckForUpdates"));

        public static void SetChecking(Button btn, ContentControl iconHost, TextBlock label) =>
            ApplyNeutral(btn, iconHost, label, "refresh", LocalizationService.Get("CheckingForUpdates"));

        public static void SetDownloading(Button btn, ContentControl iconHost, TextBlock label) =>
            Apply(btn, iconHost, label, "close", LocalizationService.Get("CancelDownload"), RoseBrush, RoseBg, RoseBorder);

        public static void SetVerifying(Button btn, ContentControl iconHost, TextBlock label) =>
            Apply(btn, iconHost, label, "refresh", LocalizationService.Get("VerifyingChecksum"), CyanBrush, CyanBg, CyanBorder);

        public static void SetReadyToRestart(Button btn, ContentControl iconHost, TextBlock label) =>
            Apply(btn, iconHost, label, "zap", LocalizationService.Get("RestartAndUpdate"), Brushes.White, EmeraldBg, EmeraldBorder);

        public static void SetResult(UpdateCheckResult res, Button btn, ContentControl iconHost, TextBlock label, TextBlock? timestampLabel = null)
        {
            if (timestampLabel != null)
            {
                timestampLabel.Text = $"{LocalizationService.Get("LastChecked")}: {DateTime.Now:h:mm tt}";
                timestampLabel.Visibility = System.Windows.Visibility.Visible;
            }

            if (res.Success && res.IsUpdateAvailable)
            {
                AudioFeedbackService.PlayConfirm();
                string cta = !string.IsNullOrEmpty(res.AssetDownloadUrl)
                    ? $"{LocalizationService.Get("InstallUpdate")} v{res.LatestVersion}"
                    : $"{LocalizationService.Get("DownloadUpdate")} v{res.LatestVersion}";
                Apply(btn, iconHost, label, "download", cta, Brushes.White, CyanStrongBg, CyanBrush);
                return;
            }

            if (res.Success)
            {
                AudioFeedbackService.PlayConfirm();
                Apply(btn, iconHost, label, "check", LocalizationService.Get("UpToDateBadge"), EmeraldBrush, EmeraldBg, EmeraldBorder);
                return;
            }

            Apply(btn, iconHost, label, "alert", LocalizationService.Get("RetryCheck"), RoseBrush, RoseBg, RoseBorder);
        }

        private static void ApplyNeutral(Button btn, ContentControl iconHost, TextBlock label, string icon, string text)
        {
            btn.ClearValue(Button.BackgroundProperty);
            btn.ClearValue(Button.BorderBrushProperty);
            btn.ClearValue(Button.ForegroundProperty);
            iconHost.Content = VectorIcons.CreateVectorPath(icon, Brushes.White, 11);
            label.Text = text;
            label.Foreground = Brushes.White;
        }

        private static void Apply(Button btn, ContentControl iconHost, TextBlock label, string icon, string text, Brush fg, Brush bg, Brush border)
        {
            iconHost.Content = VectorIcons.CreateVectorPath(icon, fg, 11);
            label.Text = text;
            label.Foreground = fg;
            btn.Foreground = fg;
            btn.Background = bg;
            btn.BorderBrush = border;
        }
    }
}
