using System.Text.Json;

namespace RemkeepStudio.Web.Services;

/// <summary>What a page is about, for search engines (schema.org, written into its head by _Layout). Only facts the page itself shows.</summary>
public static class StructuredData
{
    /// <summary>The home page: the site's name and the app.</summary>
    public static string App()
    {
        var app = new Dictionary<string, object>
        {
            ["@type"] = "SoftwareApplication",
            ["name"] = "Remkeep Studio",
            ["description"] = "A free GUI client for Redis and Valkey on Windows and Linux.",
            ["url"] = Site.Url + "/",
            ["image"] = Site.Url + "/img/og.png",
            ["screenshot"] = Site.Url + "/img/slides/keys-light.png",
            ["applicationCategory"] = "DeveloperApplication",
            ["operatingSystem"] = "Windows 10, Windows 11, Linux",
            ["downloadUrl"] = Site.Url + "/download/",
            ["releaseNotes"] = Site.Repository + "/releases",
            ["sameAs"] = Site.Repository,
            ["offers"] = new Dictionary<string, object> { ["@type"] = "Offer", ["price"] = "0", ["priceCurrency"] = "USD" },
        };

        if (Site.Release is { } release)
        {
            app["softwareVersion"] = release.Version;
            app["dateModified"] = release.Published.ToString("yyyy-MM-dd");
        }

        return Json(new Dictionary<string, object>
        {
            ["@context"] = "https://schema.org",
            ["@graph"] = new object[]
            {
                new Dictionary<string, object> { ["@type"] = "WebSite", ["name"] = "Remkeep Studio", ["url"] = Site.Url + "/" },
                app,
            },
        });
    }

    /// <summary>A docs page: its place in the site, "Docs > Streams".</summary>
    public static string Breadcrumbs(DocPage page)
    {
        (string Name, string Url)[] path = page.Slug == DocsCatalog.Home ? [("Docs", "/docs/")] : [("Docs", "/docs/"), (page.Title, page.Url)];

        return Json(new Dictionary<string, object>
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "BreadcrumbList",
            ["itemListElement"] = path.Select((p, i) => new Dictionary<string, object>
            {
                ["@type"] = "ListItem", ["position"] = i + 1, ["name"] = p.Name, ["item"] = Site.Url + p.Url,
            }),
        });
    }

    // The serializer escapes "<", so the text cannot end the script tag
    private static string Json(object data) => JsonSerializer.Serialize(data);
}
