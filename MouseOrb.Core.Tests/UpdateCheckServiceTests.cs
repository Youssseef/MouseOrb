using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MouseOrb.Services;
using Xunit;

namespace MouseOrb.Core.Tests
{
    [Collection("Localization")]
    public class UpdateCheckServiceTests : IDisposable
    {
        public UpdateCheckServiceTests() => LocalizationService.SetLanguage("en");
        public void Dispose() => LocalizationService.SetLanguage("en");

        [Theory]
        [InlineData("1.1.0", "1.0.0", true)]
        [InlineData("v1.2.0", "1.0.0", true)]
        [InlineData("2.0.0", "1.9.9", true)]
        [InlineData("1.0.1", "1.0.0", true)]
        [InlineData("1.0.0", "1.0.0", false)]
        [InlineData("0.9.0", "1.0.0", false)]
        public void IsNewerVersion_ComparesCorrectly(string latest, string current, bool expected)
        {
            Assert.Equal(expected, UpdateCheckService.IsNewerVersion(latest, current));
        }

        [Theory]
        [InlineData("https://github.com/Youssseef/MouseOrb/releases/download/v1.1.0/MouseOrb-win-x64.zip", true)]
        [InlineData("https://objects.githubusercontent.com/github-production-release-asset/file.zip", true)]
        [InlineData("http://github.com/Youssseef/MouseOrb/releases/download/v1.1.0/MouseOrb-win-x64.zip", false)]
        [InlineData("https://evil.example.com/MouseOrb-win-x64.zip", false)]
        [InlineData("https://localhost/MouseOrb-win-x64.zip", false)]
        [InlineData("file:///C:/Windows/System32/cmd.exe", false)]
        public void IsSafeDownloadUrl_EnforcesGitHubHttpsAllowlist(string url, bool expected)
        {
            Assert.Equal(expected, UpdateCheckService.IsSafeDownloadUrl(url));
        }

        [Fact]
        public void ParseGitHubReleaseJson_ExtractsVersionAssetsAndChecksums()
        {
            string json = @"{
                ""tag_name"": ""v1.2.0"",
                ""html_url"": ""https://github.com/Youssseef/MouseOrb/releases/tag/v1.2.0"",
                ""body"": ""Added native GitHub Update Center."",
                ""assets"": [
                    { ""name"": ""MouseOrb-win-x64.zip"", ""size"": 1048576, ""browser_download_url"": ""https://github.com/Youssseef/MouseOrb/releases/download/v1.2.0/MouseOrb-win-x64.zip"" },
                    { ""name"": ""SHA256SUMS.txt"", ""size"": 128, ""browser_download_url"": ""https://github.com/Youssseef/MouseOrb/releases/download/v1.2.0/SHA256SUMS.txt"" }
                ]
            }";

            var res = UpdateCheckService.ParseGitHubReleaseJson(json, "1.0.0");
            Assert.True(res.Success);
            Assert.True(res.IsUpdateAvailable);
            Assert.Equal("1.2.0", res.LatestVersion);
            Assert.Equal("MouseOrb-win-x64.zip", res.AssetFileName);
            Assert.NotNull(res.AssetDownloadUrl);
            Assert.NotNull(res.ChecksumFileUrl);
            Assert.Contains("Update Center", res.ReleaseNotes);
        }

        [Fact]
        public async Task CheckForUpdatesAsync_SendsZeroPiiQueryParameters()
        {
            Uri? capturedUri = null;
            var handler = new CapturingHttpHandler(
                "{\"tag_name\":\"v1.0.0\",\"html_url\":\"https://github.com/Youssseef/MouseOrb/releases/tag/v1.0.0\",\"assets\":[]}",
                uri => capturedUri = uri);
            var client = new HttpClient(handler);

            var res = await UpdateCheckService.CheckForUpdatesAsync(client, AppVersionInfo.LatestReleaseApiUrl, "1.0.0");
            Assert.True(res.Success);
            Assert.False(res.IsUpdateAvailable);
            Assert.NotNull(capturedUri);
            Assert.True(string.IsNullOrEmpty(capturedUri!.Query), "Update check must send zero query parameters / zero PII.");
        }

        [Fact]
        public void VerifySha256_ValidatesMatchingAndRejectsTamperedFiles()
        {
            string tempFile = Path.Combine(Path.GetTempPath(), $"mouseorb_sha_{Guid.NewGuid():N}.zip");
            try
            {
                byte[] payload = Encoding.UTF8.GetBytes("mouseorb-verified-release-bytes");
                File.WriteAllBytes(tempFile, payload);
                string expectedHash = Convert.ToHexString(SHA256.HashData(payload)).ToLowerInvariant();
                string fileName = Path.GetFileName(tempFile);
                string checksumTxt = $"{expectedHash}  {fileName}\n";

                Assert.True(UpdateDownloadService.VerifySha256(tempFile, checksumTxt, fileName));
                Assert.False(UpdateDownloadService.VerifySha256(tempFile, $"{"0".PadLeft(64, '0')}  {fileName}\n", fileName));
            }
            finally
            {
                if (File.Exists(tempFile)) File.Delete(tempFile);
            }
        }

        [Fact]
        public void Localization_IncludesUpdateKeys()
        {
            LocalizationService.SetLanguage("en");
            Assert.Equal("UPDATES & DISTRIBUTION", LocalizationService.Get("UpdatesSecTitle"));
            Assert.Equal("Check for Updates", LocalizationService.Get("CheckForUpdates"));
            Assert.Equal("Installed Version: v1.0.0", string.Format(LocalizationService.Get("InstalledVersion"), "1.0.0"));
            Assert.False(string.IsNullOrWhiteSpace(LocalizationService.Get("UpToDateBadge")));
            Assert.False(string.IsNullOrWhiteSpace(LocalizationService.Get("RestartAndUpdate")));
            Assert.False(string.IsNullOrWhiteSpace(LocalizationService.Get("OpenSourceBadge")));

            LocalizationService.SetLanguage("ar");
            Assert.Equal("تحديثات وإصدارات التطبيق", LocalizationService.Get("UpdatesSecTitle"));
            Assert.Equal("فحص التحديثات", LocalizationService.Get("CheckForUpdates"));
            Assert.Equal("الإصدار المثبت: v1.0.0", string.Format(LocalizationService.Get("InstalledVersion"), "1.0.0"));
            Assert.False(string.IsNullOrWhiteSpace(LocalizationService.Get("UpToDateBadge")));
            Assert.False(string.IsNullOrWhiteSpace(LocalizationService.Get("RestartAndUpdate")));
            Assert.False(string.IsNullOrWhiteSpace(LocalizationService.Get("OpenSourceBadge")));

            LocalizationService.SetLanguage("en");
        }

        private sealed class CapturingHttpHandler : HttpMessageHandler
        {
            private readonly string _json;
            private readonly Action<Uri?> _onRequest;

            public CapturingHttpHandler(string json, Action<Uri?> onRequest)
            {
                _json = json;
                _onRequest = onRequest;
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                _onRequest(request.RequestUri);
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(_json, Encoding.UTF8, "application/json")
                });
            }
        }
    }
}
