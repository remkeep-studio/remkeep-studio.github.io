using System;
using System.Collections.Generic;
using System.Linq;

namespace RemkeepStudio.Web.Services;

/// <summary>One documentation page: its URL slug, sidebar group, title, icon and search words.</summary>
public sealed record DocPage(string Slug, string Group, string Title, string Icon, string Summary, string Keywords = "")
{
    public string Url => Slug == DocsCatalog.Home ? "/docs/" : $"/docs/{Slug}/";
}

/// <summary>The documentation pages in sidebar order. Each one is Docs/{slug}.md.</summary>
public static class DocsCatalog
{
    public const string Home = "getting-started";

    public static IReadOnlyList<DocPage> Pages { get; } =
    [
        new(Home, "Start here", "Getting Started", "StartWindow.svg",
            "Install Remkeep Studio, connect to a server and find your way around.", "install setup requirements quick start overview windows linux appimage start window"),
        new("connections", "Start here", "Connections", "ConnClosed.svg",
            "Add servers, organize them in categories, and connect over TLS or SSH.", "ssl tls ssh tunnel agent jump host cloud azure entra aws iam elasticache memorydb cluster sentinel category timeout read-only password"),

        new("keys", "Working with data", "Keys & Values", "KeyFormNew.svg",
            "Browse the keyspace tree, edit every data type, set TTLs and view values in different formats.",
            "tree filter pattern ttl rename copy delete string list set hash sorted set json hex binary base64 messagepack protobuf php pickle gzip zstd compressed copy as command"),
        new("streams", "Working with data", "Streams", "Streams.svg",
            "Read, add and trim stream entries and manage consumer groups.", "xadd xrange xtrim consumer group pending xack xclaim"),
        new("pubsub", "Working with data", "Pub/Sub", "PubSub.svg",
            "Listen to channels and patterns live and publish messages.", "subscribe psubscribe publish channel pattern message"),
        new("console", "Working with data", "Console", "CMD.svg",
            "Run any Redis command with redis-cli style input and output.", "cli command blocking subscribe esc select suggestions autocomplete syntax history"),
        new("import-export", "Working with data", "Import & Export", "ImportKeys.svg",
            "Move keys in and out as CSV, copy databases, and back up or restore.", "csv import export copy database backup restore settings"),

        new("memory-analyzer", "Server", "Memory Analyzer", "MemoryAnalyzer.svg",
            "Find what uses your memory: prefixes, the biggest keys and totals per type.", "memory usage prefix biggest keys"),
        new("monitoring", "Server", "Monitoring & Admin", "Monitor.svg",
            "Live charts, server info and config, connected clients and the slow log.", "monitor info config clients slow log slowlog statistics"),

        new("settings", "App", "Settings & Themes", "Options.svg",
            "Options, fonts, categories, light and dark themes.", "options theme dark light font page size toolbar window layout dock category"),
        new("security", "App", "Security & Updates", "Lock.svg",
            "Read-only connections, how passwords are kept, and updates.", "read-only update sha-256 password security privacy ssh agent"),
    ];

    public static DocPage Find(string slug) =>
        Pages.FirstOrDefault(p => string.Equals(p.Slug, slug ?? Home, StringComparison.OrdinalIgnoreCase));

    public static DocPage Previous(DocPage page)
    {
        var i = IndexOf(page);
        return i > 0 ? Pages[i - 1] : null;
    }

    public static DocPage Next(DocPage page)
    {
        var i = IndexOf(page);
        return i >= 0 && i < Pages.Count - 1 ? Pages[i + 1] : null;
    }

    private static int IndexOf(DocPage page) => Pages.ToList().FindIndex(p => p.Slug == page.Slug);
}
