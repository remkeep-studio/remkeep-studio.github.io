using System.Net.Http.Headers;
using System.Text.Json;

namespace RemkeepStudio.Web.Services;

/// <summary>One file of a release.</summary>
public sealed record ReleaseFile(string Name, long Size, string Sha256)
{
    /// <summary>Always the newest release's file, so the button is right even before the site is built again.</summary>
    public string Url => $"{Site.Repository}/releases/latest/download/{Name}";

    public string SizeText => $"{Size / 1024d / 1024d:0} MB";
}

/// <summary>The app's latest release on GitHub: its version, date and installers.</summary>
public sealed record GitHubRelease(string Version, DateTime Published, ReleaseFile Windows, ReleaseFile Linux)
{
    public const string WindowsFile = "RemkeepStudio-Setup.exe";
    public const string LinuxFile = "RemkeepStudio.AppImage";

    public static async Task<GitHubRelease> Latest()
    {
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
            http.DefaultRequestHeaders.UserAgent.ParseAdd("website-build");

            // GitHub Actions passes its own token: without one, its shared addresses run out of requests
            if (Environment.GetEnvironmentVariable("GITHUB_TOKEN") is { Length: > 0 } token)
            {
                http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            using var json = JsonDocument.Parse(await http.GetStringAsync("https://api.github.com/repos/remkeep-studio/remkeep-app/releases/latest"));
            var release = json.RootElement;
            var files = release.GetProperty("assets").EnumerateArray().ToList();

            ReleaseFile File(string name)
            {
                var file = files.First(f => f.GetProperty("name").GetString() == name);
                var digest = file.TryGetProperty("digest", out var d) ? d.GetString() : null;
                return new ReleaseFile(name, file.GetProperty("size").GetInt64(), digest?.Replace("sha256:", ""));
            }

            return new GitHubRelease(release.GetProperty("tag_name").GetString()!.TrimStart('v'),
                release.GetProperty("published_at").GetDateTime(), File(WindowsFile), File(LinuxFile));
        }
        catch (Exception e)
        {
            Console.Error.WriteLine($"GitHub release: {e.Message}");
            return null;
        }
    }
}
