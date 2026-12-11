using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MouseOrb.UI;

namespace MouseOrb.Services
{
    public sealed class TrayIconService : IDisposable
    {
        private NotifyIcon? _notifyIcon;
        public event Action? OpenSettingsRequested;
        public event Action? ExitRequested;
        public event Action<int>? ProfileSwitched;
        public event Action<bool>? PauseToggled;

        public bool Initialize(nint hwnd)
        {
            try
            {
                var icon = GetValidIcon();
                _notifyIcon = new NotifyIcon
                {
                    Icon = icon,
                    Visible = true
                };

                UpdateMenu();
                LocalizationService.LanguageChanged += UpdateMenu;

                _notifyIcon.DoubleClick += (_, _) => OpenSettingsRequested?.Invoke();
                _notifyIcon.MouseClick += (s, e) =>
                {
                    if (e.Button == MouseButtons.Left)
                        OpenSettingsRequested?.Invoke();
                };

                App.Log("NotifyIcon created and visible.");
                return true;
            }
            catch (Exception ex)
            {
                App.Log($"TrayIconService error: {ex}");
                return false;
            }
        }

        public void UpdateMenu()
        {
            if (_notifyIcon == null) return;
            var s = SettingsService.Current;
            var menu = new ContextMenuStrip();
            if (LocalizationService.IsArabic) menu.RightToLeft = RightToLeft.Yes;

            menu.Items.Add(LocalizationService.Get("TrayOpen"), null, (_, _) => OpenSettingsRequested?.Invoke());
            menu.Items.Add(new ToolStripSeparator());

            var wsMenu = new ToolStripMenuItem(LocalizationService.Get("Workspaces"));
            for (int i = 0; i < s.Profiles.Count; i++)
            {
                int idx = i;
                var p = s.Profiles[i];
                var item = new ToolStripMenuItem(p.Name, null, (_, _) => ProfileSwitched?.Invoke(idx))
                {
                    Checked = (i == s.ActiveProfileIndex)
                };
                wsMenu.DropDownItems.Add(item);
            }
            menu.Items.Add(wsMenu);

            var pauseText = s.IsPaused ? LocalizationService.Get("TrayResume") : LocalizationService.Get("TrayPause");
            var pauseItem = new ToolStripMenuItem(pauseText, null, (_, _) =>
            {
                s.IsPaused = !s.IsPaused;
                SettingsService.Save();
                PauseToggled?.Invoke(s.IsPaused);
                UpdateMenu();
            })
            {
                Checked = s.IsPaused
            };
            menu.Items.Add(pauseItem);

            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(LocalizationService.Get("TrayExit"), null, (_, _) => ExitRequested?.Invoke());

            _notifyIcon.ContextMenuStrip = menu;
            UpdateTooltip();
        }

        public void UpdateTooltip()
        {
            if (_notifyIcon == null) return;
            var s = SettingsService.Current;
            if (s.IsPaused)
            {
                _notifyIcon.Text = "MouseOrb (Gestures Paused)";
            }
            else
            {
                var trigger = s.TriggerButton ?? "Right";
                var prof = s.Profiles.Count > s.ActiveProfileIndex ? s.Profiles[s.ActiveProfileIndex].Name : "Default";
                string fullText = $"MouseOrb [{prof}] ({trigger}-Click)";
                _notifyIcon.Text = fullText.Length > 63 ? fullText.Substring(0, 63) : fullText;
            }
        }

        private static Icon GetValidIcon()
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string icoPath = Path.Combine(baseDir, "app.ico");
                if (File.Exists(icoPath)) return new Icon(icoPath);

                string altIcoPath = Path.Combine(baseDir, "..", "..", "..", "app.ico");
                if (File.Exists(altIcoPath)) return new Icon(altIcoPath);

                var exePath = Process.GetCurrentProcess().MainModule?.FileName;
                if (!string.IsNullOrEmpty(exePath) && File.Exists(exePath))
                {
                    var assoc = Icon.ExtractAssociatedIcon(exePath);
                    if (assoc != null) return assoc;
                }

                return MouseOrbBrand.CreateBrandIcon();
            }
            catch (Exception ex)
            {
                App.Log($"GetValidIcon warning: {ex.Message}");
            }
            return SystemIcons.Application;
        }

        public void Dispose()
        {
            if (_notifyIcon != null)
            {
                _notifyIcon.Visible = false;
                _notifyIcon.Dispose();
                _notifyIcon = null;
            }
        }
    }
}
