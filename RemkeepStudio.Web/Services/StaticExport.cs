using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace RemkeepStudio.Web.Services;

/// <summary>
/// Writes the running site as static files: follows every link from the home page, saves each page as
/// {path}/index.html with the pictures, styles and scripts it uses, and puts the site's folder
/// ("/website") in front of every address. A link, anchor or file that does not exist is an error.
/// </summary>
public sealed partial class StaticExport(Uri server, string output)
{
    private readonly string _base = new Uri(Site.Url).AbsolutePath.TrimEnd('/');
    private readonly Dictionary<string, string> _pages = [];
    private readonly HashSet<string> _files = [];
    private readonly List<string> _errors = [];

    [GeneratedRegex("""(?<name>\s(?:href|src|data-href)=")(?<url>/[^"]*)""")]
    private static partial Regex LocalLink();

    [GeneratedRegex("""url\((?<q>["']?)(?<url>/[^)"']+)""")]
    private static partial Regex CssUrl();

    public async Task<IReadOnlyList<string>> Run()
    {
        // Only ever replaces an earlier export: "--export C:\Projects" must not empty that folder
        if (Directory.Exists(output) && Directory.EnumerateFileSystemEntries(output).Any())
        {
            if (!File.Exists(Path.Combine(output, "sitemap.xml")))
            {
                return [$"{output} is not empty and is not an earlier export. Pick another folder."];
            }

            Directory.Delete(output, recursive: true);
        }

        Directory.CreateDirectory(output);

        // og.png is linked with its full address, for social sites, so no page leads to it
        using var http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { BaseAddress = server };
        var queue = new Queue<(string Path, string From)>([("/", "start"), ("/img/og.png", "start")]);
        var seen = new HashSet<string> { "/", "/img/og.png" };

        while (queue.TryDequeue(out var next))
        {
            var response = await http.GetAsync(next.Path);

            if (response.StatusCode != HttpStatusCode.OK)
            {
                _errors.Add($"{next.Path} ({(int)response.StatusCode}), linked from {next.From}");
                continue;
            }

            var type = response.Content.Headers.ContentType?.MediaType;

            if (type == "text/html")
            {
                _pages[next.Path] = await response.Content.ReadAsStringAsync();
                Follow(LocalLink().Matches(_pages[next.Path]), next.Path);
            }
            else if (type == "text/css")
            {
                var css = await response.Content.ReadAsStringAsync();
                Follow(CssUrl().Matches(css), next.Path);
                Save(next.Path, CssUrl().Replace(css, m => $"url({m.Groups["q"].Value}{_base}{m.Groups["url"].Value}"));
            }
            else
            {
                await Save(next.Path, await response.Content.ReadAsByteArrayAsync());
            }
        }

        foreach (var (path, html) in _pages)
        {
            CheckAnchors(path, html);
            Save(path + "index.html", Rebase(html));
        }

        Save("/404.html", Rebase(await http.GetStringAsync("/not-found/")));
        Save("/sitemap.xml", $"""
            <?xml version="1.0" encoding="UTF-8"?>
            <urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">
            {string.Join("\n", _pages.Keys.Order(StringComparer.Ordinal).Select(p => $"  <url><loc>{Site.Url}{p}</loc>{LastChange(p)}</url>"))}
            </urlset>

            """);

        Save("/robots.txt", $"User-agent: *\nAllow: /\n\nSitemap: {Site.Url}/sitemap.xml\n");

        // Google Search Console checks that this file stays on the site; no page links to it
        await Save("/google8499df5db142f0da.html", await http.GetByteArrayAsync("/google8499df5db142f0da.html"));

        Console.WriteLine($"{_pages.Count} pages and {_files.Count - _pages.Count} files for {Site.Url}/ in {output}");
        return _errors;

        void Follow(MatchCollection links, string from)
        {
            foreach (Match link in links)
            {
                var path = WebUtility.HtmlDecode(link.Groups["url"].Value).Split('#', '?')[0];

                // One address per page: "/docs" would redirect to "/docs/" on GitHub Pages
                if (!path.EndsWith('/') && !Path.HasExtension(path))
                {
                    _errors.Add($"{path} needs a slash at the end, linked from {from}");
                }
                else if (seen.Add(path))
                {
                    queue.Enqueue((path, from));
                }
            }
        }
    }

    /// <summary>When a page's text last changed: its file's latest commit, or a newer app release on the pages that show one. Left out when unknown.</summary>
    private static string LastChange(string path)
    {
        var file = path switch
        {
            "/" => "Views/Home/Index.cshtml",
            "/download/" => "Views/Home/Download.cshtml",
            _ => "Docs/" + (path == "/docs/" ? DocsCatalog.Home : path.Split('/')[2]) + ".md",
        };

        using var git = Process.Start(new ProcessStartInfo("git", ["log", "-1", "--format=%cI", "--", file])
            { WorkingDirectory = Site.Content, RedirectStandardOutput = true, UseShellExecute = false });
        var date = git!.StandardOutput.ReadToEnd().Trim();
        git.WaitForExit();

        if (git.ExitCode != 0 || !DateTimeOffset.TryParse(date, CultureInfo.InvariantCulture, out var changed))
        {
            return "";
        }

        if (!path.StartsWith("/docs/") && Site.Release?.Published is { } published && published > changed.UtcDateTime)
        {
            changed = published;
        }

        return $"<lastmod>{changed.UtcDateTime:yyyy-MM-dd}</lastmod>";
    }

    private string Rebase(string html) => LocalLink().Replace(html, m => $"{m.Groups["name"].Value}{_base}{m.Groups["url"].Value}");

    private void CheckAnchors(string path, string html)
    {
        foreach (Match link in Regex.Matches(html, "\\shref=\"(?<page>/[^\"#]*)?#(?<id>[^\"]+)\""))
        {
            var target = link.Groups["page"].Success ? link.Groups["page"].Value : path;
            var id = Uri.UnescapeDataString(WebUtility.HtmlDecode(link.Groups["id"].Value));

            if (!_pages.TryGetValue(target, out var page) || !page.Contains($"id=\"{id}\"", StringComparison.Ordinal))
            {
                _errors.Add($"{target}#{id} does not exist, linked from {path}");
            }
        }
    }

    private void Save(string path, string text) =>
        Save(path, new UTF8Encoding(false).GetBytes(text.TrimStart('\uFEFF').Replace("\r\n", "\n"))).GetAwaiter().GetResult();

    private async Task Save(string path, byte[] bytes)
    {
        var file = Path.Combine(output, path.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        await File.WriteAllBytesAsync(file, bytes);
        _files.Add(path);
    }
}
