using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MouseOrb.Services
{
    public class UpdateStageResult
    {
        public bool Success { get; set; }
        public bool ChecksumVerified { get; set; }
        public string? ExtractDir { get; set; }
        public string ErrorMessage { get; set; } = "";
    }

    public static class UpdateDownloadService
    {
        private static readonly HttpClient _httpClient = CreateHttpClient();

        private static HttpClient CreateHttpClient()
        {
            var client = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
            client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("MouseOrb", AppVersionInfo.CurrentVersion));
            return client;
        }

        public static async Task<UpdateStageResult> DownloadAndStageAsync(
            UpdateCheckResult update,
            IProgress<double>? progress = null,
            Action? onVerifying = null,
            CancellationToken ct = default,
            HttpClient? client = null)
        {
            var result = new UpdateStageResult();
            if (string.IsNullOrWhiteSpace(update.AssetDownloadUrl) || !UpdateCheckService.IsSafeDownloadUrl(update.AssetDownloadUrl))
            {
                result.ErrorMessage = "No verified GitHub release archive found.";
                return result;
            }

            string stageRoot = Path.Combine(Path.GetTempPath(), "MouseOrbUpdate", SanitizeVersion(update.LatestVersion));
            string zipPath = Path.Combine(stageRoot, update.AssetFileName ?? "MouseOrb-win-x64.zip");
            string extractDir = Path.Combine(stageRoot, "extracted");

            try
            {
                if (Directory.Exists(stageRoot)) Directory.Delete(stageRoot, true);
                Directory.CreateDirectory(stageRoot);

                var http = client ?? _httpClient;
                using (var resp = await http.GetAsync(update.AssetDownloadUrl, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false))
                {
                    resp.EnsureSuccessStatusCode();
                    long totalBytes = resp.Content.Headers.ContentLength ?? update.AssetSizeBytes;

                    await using var src = await resp.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
                    await using var dst = new FileStream(zipPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, true);
                    byte[] buffer = new byte[81920];
                    long downloaded = 0;
                    int read;
                    while ((read = await src.ReadAsync(buffer, ct).ConfigureAwait(false)) > 0)
                    {
                        await dst.WriteAsync(buffer.AsMemory(0, read), ct).ConfigureAwait(false);
                        downloaded += read;
                        if (totalBytes > 0) progress?.Report(Math.Clamp((double)downloaded / totalBytes * 100.0, 0, 100));
                    }
                }

                onVerifying?.Invoke();
                if (!string.IsNullOrWhiteSpace(update.ChecksumFileUrl) && UpdateCheckService.IsSafeDownloadUrl(update.ChecksumFileUrl))
                {
                    string checksums = await http.GetStringAsync(update.ChecksumFileUrl, ct).ConfigureAwait(false);
                    if (!VerifySha256(zipPath, checksums, Path.GetFileName(zipPath)))
                    {
                        SafeDeleteDir(stageRoot);
                        result.ErrorMessage = LocalizationService.Get("ChecksumMismatch");
                        return result;
                    }
                    result.ChecksumVerified = true;
                }

                ZipFile.ExtractToDirectory(zipPath, extractDir, true);
                result.Success = true;
                result.ExtractDir = extractDir;
                return result;
            }
            catch (OperationCanceledException)
            {
                SafeDeleteDir(stageRoot);
                result.ErrorMessage = "Canceled";
                return result;
            }
            catch (Exception ex)
            {
                SafeDeleteDir(stageRoot);
                result.ErrorMessage = ex.Message;
                return result;
            }
        }

        public static bool VerifySha256(string filePath, string checksumFileContent, string targetFileName)
        {
            if (!File.Exists(filePath) || string.IsNullOrWhiteSpace(checksumFileContent)) return false;
            string? expectedHash = ParseExpectedHash(checksumFileContent, targetFileName);
            if (string.IsNullOrWhiteSpace(expectedHash)) return false;

            using var stream = File.OpenRead(filePath);
            byte[] hashBytes = SHA256.HashData(stream);
            string actualHash = Convert.ToHexString(hashBytes);
            return actualHash.Equals(expectedHash, StringComparison.OrdinalIgnoreCase);
        }

        public static string? ParseExpectedHash(string checksumFileContent, string targetFileName)
        {
            foreach (var rawLine in checksumFileContent.Split('\n', StringSplitOptions.RemoveEmptyEntries))
            {
                string line = rawLine.Trim();
                if (line.Length < 64) continue;
                var parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2)
                {
                    string hash = parts[0].Trim();
                    string file = parts[^1].Trim().TrimStart('*');
                    if (file.Equals(targetFileName, StringComparison.OrdinalIgnoreCase) && hash.Length == 64)
                        return hash;
                }
            }
            return null;
        }

        public static bool LaunchUpdaterAndExit(string extractDir, string? installDir = null)
        {
            string targetDir = (installDir ?? AppDomain.CurrentDomain.BaseDirectory).TrimEnd('\\', '/');
            if (!CanWriteToDirectory(targetDir)) return false;

            string sourceDir = ResolveExtractedAppRoot(extractDir);
            string scriptPath = Path.Combine(Path.GetTempPath(), "MouseOrbUpdate", "apply_update.ps1");
            int pid = Environment.ProcessId;
            string exePath = Path.Combine(targetDir, "MouseOrb.exe");

            string script = $@"
$ErrorActionPreference = 'SilentlyContinue'
Wait-Process -Id {pid} -Timeout 15
Start-Sleep -Milliseconds 400
Copy-Item -Path '{EscapePs(sourceDir)}\*' -Destination '{EscapePs(targetDir)}' -Recurse -Force
if (Test-Path '{EscapePs(exePath)}') {{ Start-Process -FilePath '{EscapePs(exePath)}' }}
Start-Sleep -Seconds 2
Remove-Item -Path '{EscapePs(Path.GetDirectoryName(scriptPath) ?? "")}' -Recurse -Force
";
            File.WriteAllText(scriptPath, script, Encoding.UTF8);
            Process.Start(new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = $"-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File \"{scriptPath}\"",
                UseShellExecute = false,
                CreateNoWindow = true
            });

            System.Windows.Application.Current?.Dispatcher.Invoke(() =>
            {
                (System.Windows.Application.Current as App)?.ExitApp();
            });
            return true;
        }

        private static string ResolveExtractedAppRoot(string extractDir)
        {
            if (File.Exists(Path.Combine(extractDir, "MouseOrb.exe"))) return extractDir;
            var subDirs = Directory.GetDirectories(extractDir);
            if (subDirs.Length == 1 && File.Exists(Path.Combine(subDirs[0], "MouseOrb.exe"))) return subDirs[0];
            return extractDir;
        }

        private static bool CanWriteToDirectory(string dir)
        {
            try
            {
                string probe = Path.Combine(dir, $".mouseorb_write_test_{Guid.NewGuid():N}");
                File.WriteAllText(probe, "ok");
                File.Delete(probe);
                return true;
            }
            catch { return false; }
        }

        private static string SanitizeVersion(string v) =>
            System.Text.RegularExpressions.Regex.Replace(v ?? "latest", @"[^0-9A-Za-z\.\-_]", "");

        private static string EscapePs(string s) => s.Replace("'", "''");

        private static void SafeDeleteDir(string path)
        {
            try { if (Directory.Exists(path)) Directory.Delete(path, true); } catch { }
        }
    }
}
