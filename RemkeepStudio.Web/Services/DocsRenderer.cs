using System.Net;
using System.Text.RegularExpressions;
using Markdig;
using Markdig.Extensions.AutoIdentifiers;

namespace RemkeepStudio.Web.Services;

/// <summary>
/// Renders a page of the app's user guide (Docs/{slug}.md) in the site's own design.
/// The guide is written for GitHub; what GitHub needs and the site shows itself is left out here.
/// </summary>
public static partial class DocsRenderer
{
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder()
        .UseAutoIdentifiers(AutoIdentifierOptions.GitHub) // the same "#anchors" as on GitHub
        .UseAlertBlocks()
        .UsePipeTables()
        .Build();

    private const string Svg = """<svg class="ic" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">""";

    [GeneratedRegex(@"^\[Docs\]\(README\.md\) / [^\n]+\n+")]
    private static partial Regex Breadcrumb();

    // The title, and the summary under it, which the site takes from DocsCatalog
    [GeneratedRegex(@"^# [^\n]+\n+[^\n]+\n+")]
    private static partial Regex Title();

    [GeneratedRegex(@"\n---\n+\[[^\n]+\]\([^\n]+\)\s*$")]
    private static partial Regex Pager();

    [GeneratedRegex(@"\]\((?<page>[a-z\-]+)\.md(?<anchor>#[^)]*)?\)")]
    private static partial Regex PageLink();

    [GeneratedRegex("""<p><img src="images/(?<file>[^"]+)" alt="(?<alt>[^"]*)" /></p>""")]
    private static partial Regex Image();

    [GeneratedRegex("""<div class="markdown-alert markdown-alert-(?<kind>\w+)">\s*<p class="markdown-alert-title">.*?</p>(?<text>.*?)</div>""", RegexOptions.Singleline)]
    private static partial Regex Alert();

    [GeneratedRegex("""<a href="(?<url>https://[^"]+)">""")]
    private static partial Regex ExternalLink();

    [GeneratedRegex("""<h(?<level>[23]) id="(?<id>[^"]+)">(?<title>.*?)</h[23]>""")]
    private static partial Regex Heading();

    public static string Html(DocPage page)
    {
        var text = File.ReadAllText(Path.Combine(Site.Content, "Docs", page.Slug + ".md")).Replace("\r\n", "\n");

        text = Breadcrumb().Replace(text, "");
        text = Title().Replace(text, "");
        text = Pager().Replace(text, "\n");
        text = PageLink().Replace(text, m =>
        {
            var target = DocsCatalog.Find(m.Groups["page"].Value)
                         ?? throw new InvalidOperationException($"{page.Slug}.md links to {m.Groups["page"].Value}.md, which is not in DocsCatalog.");
            return $"]({target.Url}{m.Groups["anchor"].Value})";
        });

        var html = Markdown.ToHtml(text, Pipeline);

        html = Image().Replace(html, m =>
        {
            var (width, height) = PngSize(Path.Combine(Site.Content, "wwwroot", "img", "docs", m.Groups["file"].Value));
            var src = "/img/docs/" + m.Groups["file"].Value;
            var img = $"<img src=\"{src}\" alt=\"{m.Groups["alt"].Value}\" width=\"{width}\" height=\"{height}\" loading=\"lazy\" />";

            // Pictures of the whole window are shown smaller than they are, so they open at full size
            return width < 800
                ? $"<figure class=\"app-frame small\">{img}</figure>"
                : $"<figure><a class=\"app-frame zoom\" href=\"{src}\" title=\"Open at full size\">{img}</a></figure>";
        });

        html = Alert().Replace(html, m => Callout(m.Groups["kind"].Value, m.Groups["text"].Value.Trim()));
        html = html.Replace("<table>", """<div class="table-scroll"><table class="doc-table">""").Replace("</table>", "</table></div>")
            .Replace("<kbd>", """<kbd class="kbd">""")
            .Replace("<pre><code>", """<div class="code-block"><button class="copy-btn" type="button">Copy</button><pre><code>""")
            .Replace("</code></pre>", "</code></pre></div>");

        return ExternalLink().Replace(html, """<a href="${url}" target="_blank" rel="noopener">""");
    }

    /// <summary>The "##" sections of a rendered page, for the "On this page" list.</summary>
    public static IReadOnlyList<(string Id, string Title)> Sections(string html) =>
        Heading().Matches(html).Where(m => m.Groups["level"].Value == "2").Select(m => (m.Groups["id"].Value, Text(m.Groups["title"].Value))).ToList();

    /// <summary>
    /// What the docs search looks through: one entry per page and one per section, with its plain text.
    /// Addresses are relative to /docs/, so they also work when the site is in a folder.
    /// </summary>
    public static IEnumerable<object> SearchIndex()
    {
        foreach (var page in DocsCatalog.Pages)
        {
            var html = Html(page);
            var url = page.Slug == DocsCatalog.Home ? "./" : page.Slug + "/";
            var headings = Heading().Matches(html).ToList();
            var intro = headings.Count > 0 ? html[..headings[0].Index] : html;

            yield return new { page = page.Title, section = "", url, text = page.Summary + " " + Text(intro), words = page.Keywords };

            for (var i = 0; i < headings.Count; i++)
            {
                var start = headings[i].Index + headings[i].Length;
                var end = i + 1 < headings.Count ? headings[i + 1].Index : html.Length;

                yield return new { page = page.Title, section = Text(headings[i].Groups["title"].Value), url = url + "#" + headings[i].Groups["id"].Value, text = Text(html[start..end]), words = "" };
            }
        }
    }

    private static string Text(string html)
    {
        html = html.Replace(">Copy</button>", "></button>");
        html = Regex.Replace(html, "</(p|li|td|th|tr|pre|div|h3)>", " ");
        return Regex.Replace(WebUtility.HtmlDecode(Regex.Replace(html, "<[^>]+>", "")), @"\s+", " ").Trim();
    }


    private static string Callout(string kind, string html)
    {
        var (name, label, icon) = kind switch
        {
            "warning" or "caution" => ("warn", "Warning", """<path d="M12 3l10 18H2z" /><path d="M12 10v5M12 18h.01" />"""),
            "tip" => ("tip", "Tip", """<path d="M9 18h6M10 21h4M12 3a6 6 0 0 0-3.5 10.9c.6.5 1 1.2 1 2.1h5c0-.9.4-1.6 1-2.1A6 6 0 0 0 12 3z" />"""),
            _ => ("note", "Note", """<circle cx="12" cy="12" r="9" /><path d="M12 11v5M12 8h.01" />"""),
        };

        return $"""<div class="callout {name}" role="note" aria-label="{WebUtility.HtmlEncode(label)}">{Svg}{icon}</svg><div>{html}</div></div>""";
    }

    /// <summary>Width and height, so the page keeps its place while pictures load (bytes 16 to 23 of a PNG).</summary>
    public static (int Width, int Height) PngSize(string path)
    {
        var b = File.ReadAllBytes(path);
        return (b[16] << 24 | b[17] << 16 | b[18] << 8 | b[19], b[20] << 24 | b[21] << 16 | b[22] << 8 | b[23]);
    }
}
