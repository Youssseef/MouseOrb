using System.Reflection;

namespace MouseOrb.Services
{
    /// <summary>
    /// Static application version and open-source repository metadata.
    /// Contains zero hardware identifiers, usernames, or telemetry.
    /// </summary>
    public static class AppVersionInfo
    {
        public const string GitHubOwner = "Youssseef";
        public const string GitHubRepo = "MouseOrb";
        public const string RepositoryUrl = $"https://github.com/{GitHubOwner}/{GitHubRepo}";
        public const string ReleasesPageUrl = $"{RepositoryUrl}/releases/latest";
        public const string LatestReleaseApiUrl = $"https://api.github.com/repos/{GitHubOwner}/{GitHubRepo}/releases/latest";
        public const string ReleasesListApiUrl = $"https://api.github.com/repos/{GitHubOwner}/{GitHubRepo}/releases?per_page=1";

        public static string CurrentVersion { get; } = ResolveVersion();

        private static string ResolveVersion()
        {
            var v = Assembly.GetExecutingAssembly().GetName().Version;
            if (v == null) return "1.0.0";
            return $"{v.Major}.{v.Minor}.{(v.Build >= 0 ? v.Build : 0)}";
        }
    }
}
