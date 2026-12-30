namespace RemkeepStudio.Web.Services;

/// <summary>What every page needs to know about the site itself.</summary>
public static class Site
{
    public const string Repository = "https://github.com/remkeep-studio/remkeep-app";

    /// <summary>The app in the Microsoft Store.</summary>
    public const string Store = "https://apps.microsoft.com/detail/9NKNBPQ9P7D7";

    /// <summary>The public address, without a slash at the end: canonical links, social previews and the sitemap.</summary>
    public static string Url { get; set; }

    /// <summary>The project folder, which holds Docs.</summary>
    public static string Content { get; set; }

    /// <summary>The app's latest release; null when GitHub could not be reached.</summary>
    public static GitHubRelease Release { get; set; }
}
