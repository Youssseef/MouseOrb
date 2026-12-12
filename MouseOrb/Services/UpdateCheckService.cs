using System;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace MouseOrb.Services
{
    public class UpdateCheckResult
    {
        public bool Success { get; set; }
        public bool IsUpdateAvailable { get; set; }
        public string LatestVersion { get; set; } = AppVersionInfo.CurrentVersion;
        public string DownloadUrl { get; set; } = AppVersionInfo.ReleasesPageUrl;
        public string? AssetDownloadUrl { get; set; }
        public string? AssetFileName { get; set; }
        public string? ChecksumFileUrl { get; set; }
        public long AssetSizeBytes { get; set; }
        public string ReleaseNotes { get; set; } = "";
        public string ErrorMessage { get; set; } = "";
    }

    public static class UpdateCheckService
    {
        private static readonly HttpClient _httpClient = CreateHttpClient();

        private static readonly string[] AllowedDownloadHosts =
        {
            "github.com",
            "objects.githubusercontent.com",
            "release-assets.githubusercontent.com",
            "github-releases.githubusercontent.com"
        };

        private static HttpClient CreateHttpClient()
        {
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("MouseOrb", AppVersionInfo.CurrentVersion));
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
            return client;
        }

        public static async Task<UpdateCheckResult> CheckForUpdatesAsync(
            HttpClient? client = null,
            string? apiUrl = null,
            string? currentVersion = null,
            CancellationToken ct = default)
        {
            string curVer = currentVersion ?? AppVersionInfo.CurrentVersion;
            var res = new UpdateCheckResult { LatestVersion = curVer };

            try
            {
                var http = client ?? _httpClient;
                string targetUrl = apiUrl ?? AppVersionInfo.LatestReleaseApiUrl;

                using var req = new HttpRequestMessage(HttpMethod.Get, targetUrl);
                if (client != null)
                {
                    req.Headers.UserAgent.Add(new ProductInfoHeaderValue("MouseOrb", curVer));
                    req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
                }

                using var response = await http.SendAsync(req, ct).ConfigureAwait(false);
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound && apiUrl == null)
                {
                    using var listReq = new HttpRequestMessage(HttpMethod.Get, AppVersionInfo.ReleasesListApiUrl);
                    using var listResp = await http.SendAsync(listReq, ct).ConfigureAwait(false);
                    if (listResp.IsSuccessStatusCode)
                    {
                        string listJson = await listResp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
                        return ParseGitHubReleasesArrayJson(listJson, curVer);
                    }
                    res.ErrorMessage = "GitHub Releases unavailable (repo may be private).";
                    return res;
                }

                if (!response.IsSuccessStatusCode)
                {
                    res.ErrorMessage = $"HTTP {(int)response.StatusCode}";
                    return res;
                }

                string json = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
                return ParseGitHubReleaseJson(json, curVer);
            }
            catch (Exception ex)
            {
                res.ErrorMessage = ex.Message;
                return res;
            }
        }

        public static UpdateCheckResult ParseGitHubReleasesArrayJson(string json, string currentVersion)
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind == JsonValueKind.Array && doc.RootElement.GetArrayLength() > 0)
            {
                return ParseGitHubReleaseJson(doc.RootElement[0].GetRawText(), currentVersion);
            }
            return new UpdateCheckResult
            {
                Success = true,
                IsUpdateAvailable = false,
                LatestVersion = currentVersion
            };
        }

        public static UpdateCheckResult ParseGitHubReleaseJson(string json, string currentVersion)
        {
            var res = new UpdateCheckResult { LatestVersion = currentVersion };
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (root.TryGetProperty("tag_name", out var tagProp))
            {
                string rawTag = (tagProp.GetString() ?? "").Trim();
                res.LatestVersion = rawTag.StartsWith("v", StringComparison.OrdinalIgnoreCase) ? rawTag[1..] : rawTag;
            }

            if (root.TryGetProperty("html_url", out var htmlProp))
            {
                string? pageUrl = htmlProp.GetString();
                if (IsSafeWebUrl(pageUrl)) res.DownloadUrl = pageUrl!.Trim();
            }

            if (root.TryGetProperty("body", out var bodyProp))
                res.ReleaseNotes = (bodyProp.GetString() ?? "").Trim();

            if (root.TryGetProperty("assets", out var assetsProp) && assetsProp.ValueKind == JsonValueKind.Array)
            {
                string? fallbackZipUrl = null;
                string? fallbackZipName = null;
                long fallbackZipSize = 0;

                foreach (var asset in assetsProp.EnumerateArray())
                {
                    string name = asset.TryGetProperty("name", out var nProp) ? (nProp.GetString() ?? "") : "";
                    string url = asset.TryGetProperty("browser_download_url", out var uProp) ? (uProp.GetString() ?? "") : "";
                    long size = asset.TryGetProperty("size", out var sProp) && sProp.TryGetInt64(out var s) ? s : 0;

                    if (!IsSafeDownloadUrl(url)) continue;

                    if (name.Equals("SHA256SUMS.txt", StringComparison.OrdinalIgnoreCase))
                    {
                        res.ChecksumFileUrl = url;
                        continue;
                    }

                    if (name.Equals("MouseOrb-win-x64.zip", StringComparison.OrdinalIgnoreCase))
                    {
                        res.AssetDownloadUrl = url;
                        res.AssetFileName = name;
                        res.AssetSizeBytes = size;
                    }
                    else if (fallbackZipUrl == null && name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                    {
                        fallbackZipUrl = url;
                        fallbackZipName = name;
                        fallbackZipSize = size;
                    }
                }

                if (res.AssetDownloadUrl == null && fallbackZipUrl != null)
                {
                    res.AssetDownloadUrl = fallbackZipUrl;
                    res.AssetFileName = fallbackZipName;
                    res.AssetSizeBytes = fallbackZipSize;
                }
            }

            res.Success = true;
            res.IsUpdateAvailable = IsNewerVersion(res.LatestVersion, currentVersion);
            return res;
        }

        public static bool IsSafeDownloadUrl(string? rawUrl)
        {
            if (!IsSafeWebUrl(rawUrl)) return false;
            var uri = new Uri(rawUrl!.Trim());
            foreach (var host in AllowedDownloadHosts)
            {
                if (uri.Host.Equals(host, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        public static bool IsSafeWebUrl(string? rawUrl)
        {
            if (string.IsNullOrWhiteSpace(rawUrl)) return false;
            if (!Uri.TryCreate(rawUrl.Trim(), UriKind.Absolute, out var uri)) return false;
            if (uri.Scheme != Uri.UriSchemeHttps) return false;
            if (uri.IsLoopback || uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase)) return false;
            return true;
        }

        public static bool IsNewerVersion(string latest, string current)
        {
            string cleanLatest = (latest ?? "").Trim().TrimStart('v', 'V');
            string cleanCurrent = (current ?? "").Trim().TrimStart('v', 'V');
            if (Version.TryParse(cleanLatest, out var lVer) && Version.TryParse(cleanCurrent, out var cVer))
                return lVer > cVer;
            return string.Compare(cleanLatest, cleanCurrent, StringComparison.OrdinalIgnoreCase) > 0;
        }

        public static void OpenDownloadPage(string? targetUrl = null)
        {
            string url = IsSafeWebUrl(targetUrl) ? targetUrl!.Trim() : AppVersionInfo.ReleasesPageUrl;
            try { Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true }); }
            catch (Exception ex) { App.Log($"[UpdateCheckService] Failed to open URL: {ex.Message}"); }
        }
    }
}
