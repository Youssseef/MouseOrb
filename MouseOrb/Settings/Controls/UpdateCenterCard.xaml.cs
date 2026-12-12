using System;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using MouseOrb.Services;
using MouseOrb.UI;

namespace MouseOrb.Settings.Controls
{
    public partial class UpdateCenterCard : System.Windows.Controls.UserControl
    {
        private UpdateCheckResult? _availableUpdate;
        private string? _stagedExtractDir;
        private CancellationTokenSource? _downloadCts;
        private bool _isInitializing;

        public UpdateCenterCard()
        {
            InitializeComponent();
        }

        public void InitializeState()
        {
            _isInitializing = true;
            AutoCheckToggle.IsChecked = SettingsService.Current.AutoCheckUpdates;
            _isInitializing = false;
            ApplyLocalization();
        }

        public void ApplyLocalization()
        {
            UpdatesSecTitle.Text = LocalizationService.Get("UpdatesSecTitle");
            InstalledVersionTxt.Text = string.Format(LocalizationService.Get("InstalledVersion"), AppVersionInfo.CurrentVersion);
            OpenSourceBadgeTxt.Text = LocalizationService.Get("OpenSourceBadge");
            AutoCheckLabelTxt.Text = LocalizationService.Get("AutoCheckUpdatesLabel");
            AutoCheckDescTxt.Text = LocalizationService.Get("AutoCheckUpdatesDesc");
            SourceRepoBtn.Content = LocalizationService.Get("ViewOnGitHub");
            ViewGitHubReleaseBtn.Content = LocalizationService.Get("ViewOnGitHub");

            if (_stagedExtractDir != null)
                UpdateStatusPresenter.SetReadyToRestart(CheckUpdatesBtn, BtnIconHost, BtnTextHost);
            else if (_downloadCts != null)
                UpdateStatusPresenter.SetDownloading(CheckUpdatesBtn, BtnIconHost, BtnTextHost);
            else if (_availableUpdate != null)
                UpdateStatusPresenter.SetResult(_availableUpdate, CheckUpdatesBtn, BtnIconHost, BtnTextHost);
            else
                UpdateStatusPresenter.SetIdle(CheckUpdatesBtn, BtnIconHost, BtnTextHost);
        }

        private async void CheckUpdatesBtn_Click(object sender, RoutedEventArgs e)
        {
            AudioFeedbackService.PlayTick();

            if (_downloadCts != null)
            {
                _downloadCts.Cancel();
                return;
            }

            if (!string.IsNullOrEmpty(_stagedExtractDir))
            {
                if (!UpdateDownloadService.LaunchUpdaterAndExit(_stagedExtractDir))
                    UpdateCheckService.OpenDownloadPage(_availableUpdate?.DownloadUrl);
                return;
            }

            if (_availableUpdate != null && _availableUpdate.IsUpdateAvailable)
            {
                if (string.IsNullOrEmpty(_availableUpdate.AssetDownloadUrl))
                {
                    UpdateCheckService.OpenDownloadPage(_availableUpdate.DownloadUrl);
                    return;
                }
                await StartInAppDownloadAsync(_availableUpdate);
                return;
            }

            CheckUpdatesBtn.IsEnabled = false;
            UpdateStatusPresenter.SetChecking(CheckUpdatesBtn, BtnIconHost, BtnTextHost);
            var res = await UpdateCheckService.CheckForUpdatesAsync();
            CheckUpdatesBtn.IsEnabled = true;

            SettingsService.Current.LastUpdateCheckUtc = DateTime.UtcNow;
            SettingsService.Save();

            UpdateStatusPresenter.SetResult(res, CheckUpdatesBtn, BtnIconHost, BtnTextHost, LastCheckedTxt);
            if (res.Success && res.IsUpdateAvailable)
            {
                _availableUpdate = res;
                UpdateDetailsPanel.Visibility = Visibility.Visible;
                DownloadProgressBar.Visibility = Visibility.Collapsed;
                UpdateStatusLineTxt.Text = string.Format(LocalizationService.Get("UpdateAvailable"), res.LatestVersion);
                ReleaseNotesTxt.Text = string.IsNullOrWhiteSpace(res.ReleaseNotes)
                    ? LocalizationService.Get("UpdateReadyToCheck")
                    : res.ReleaseNotes;
            }
            else if (!res.Success)
            {
                _availableUpdate = null;
                UpdateDetailsPanel.Visibility = Visibility.Visible;
                DownloadProgressBar.Visibility = Visibility.Collapsed;
                UpdateStatusLineTxt.Text = LocalizationService.Get("CheckFailed");
                ReleaseNotesTxt.Text = res.ErrorMessage;
            }
            else
            {
                _availableUpdate = null;
                UpdateDetailsPanel.Visibility = Visibility.Collapsed;
            }
        }

        private async System.Threading.Tasks.Task StartInAppDownloadAsync(UpdateCheckResult update)
        {
            _downloadCts = new CancellationTokenSource();
            UpdateDetailsPanel.Visibility = Visibility.Visible;
            DownloadProgressBar.Visibility = Visibility.Visible;
            DownloadProgressBar.Value = 0;
            UpdateStatusLineTxt.Text = LocalizationService.Get("DownloadingUpdate");
            UpdateStatusPresenter.SetDownloading(CheckUpdatesBtn, BtnIconHost, BtnTextHost);

            var progress = new Progress<double>(pct =>
            {
                DownloadProgressBar.Value = pct;
                UpdateStatusLineTxt.Text = $"{LocalizationService.Get("DownloadingUpdate")} {(int)Math.Round(pct)}%";
            });

            var stage = await UpdateDownloadService.DownloadAndStageAsync(
                update,
                progress,
                () => Dispatcher.Invoke(() =>
                {
                    UpdateStatusLineTxt.Text = LocalizationService.Get("VerifyingChecksum");
                    UpdateStatusPresenter.SetVerifying(CheckUpdatesBtn, BtnIconHost, BtnTextHost);
                }),
                _downloadCts.Token);

            _downloadCts.Dispose();
            _downloadCts = null;

            if (stage.Success && !string.IsNullOrEmpty(stage.ExtractDir))
            {
                _stagedExtractDir = stage.ExtractDir;
                DownloadProgressBar.Value = 100;
                UpdateStatusLineTxt.Text = LocalizationService.Get("UpdateReadyToRestart");
                UpdateStatusPresenter.SetReadyToRestart(CheckUpdatesBtn, BtnIconHost, BtnTextHost);
                AudioFeedbackService.PlayConfirm();
                return;
            }

            DownloadProgressBar.Visibility = Visibility.Collapsed;
            UpdateStatusLineTxt.Text = string.IsNullOrWhiteSpace(stage.ErrorMessage)
                ? LocalizationService.Get("CheckFailed")
                : stage.ErrorMessage;
            UpdateStatusPresenter.SetResult(update, CheckUpdatesBtn, BtnIconHost, BtnTextHost);
        }

        private void AutoCheckToggle_Changed(object sender, RoutedEventArgs e)
        {
            if (_isInitializing) return;
            AudioFeedbackService.PlayTick();
            SettingsService.Current.AutoCheckUpdates = AutoCheckToggle.IsChecked == true;
            SettingsService.Save();
        }

        private void SourceRepoBtn_Click(object sender, RoutedEventArgs e)
        {
            AudioFeedbackService.PlayTick();
            UpdateCheckService.OpenDownloadPage(AppVersionInfo.RepositoryUrl);
        }

        private void ViewGitHubReleaseBtn_Click(object sender, RoutedEventArgs e)
        {
            AudioFeedbackService.PlayTick();
            UpdateCheckService.OpenDownloadPage(_availableUpdate?.DownloadUrl ?? AppVersionInfo.ReleasesPageUrl);
        }
    }
}
