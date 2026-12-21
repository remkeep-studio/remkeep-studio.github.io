namespace RemkeepStudio.Web.Services;

/// <summary>One documentation page: its URL slug, sidebar group, title, icon and extra words for the docs search.</summary>
public sealed record DocPage(string Slug, string Group, string Title, string Icon, string Summary, string Keywords = "")
{
    /// <summary>The browser tab and search engines: says "Redis", which the page's own title leaves out. Up to 42 characters, as " · Remkeep Studio" follows.</summary>
    public required string SearchTitle { get; init; }

    /// <summary>The text under the title in search results: up to about 155 characters.</summary>
    public required string Description { get; init; }

    public string Url => Slug == DocsCatalog.Home ? "/docs/" : $"/docs/{Slug}/";
}

/// <summary>The documentation pages in sidebar order. Each one is Docs/{slug}.md.</summary>
public static class DocsCatalog
{
    public const string Home = "getting-started";

    public static IReadOnlyList<DocPage> Pages { get; } =
    [
        new(Home, "Start here", "Getting Started", "StartWindow.svg",
            "Install Remkeep Studio, connect to a server and find your way around.", "install setup requirements quick start overview windows linux appimage start window")
        {
            SearchTitle = "Documentation: install and connect",
            Description = "Install Remkeep Studio on Windows or Linux, connect to your first Redis or Valkey server, and find your way around the main window."
        },
        new("connections", "Start here", "Connections", "ConnClosed.svg",
            "Add servers, organize them in categories, and connect over TLS or SSH.", "ssl tls ssh tunnel agent jump host cloud azure entra aws iam elasticache memorydb cluster sentinel category timeout read-only password")
        {
            SearchTitle = "Connect to Redis with TLS, SSH or Cluster",
            Description = "Connect to Redis and Valkey over TLS or an SSH tunnel, to a Redis Cluster, or to Azure and AWS caches with cloud sign-in. Group servers in categories."
        },

        new("keys", "Working with data", "Keys & Values", "KeyFormNew.svg",
            "Browse the keyspace tree, edit every data type, set TTLs and view values in different formats.",
            "tree filter pattern ttl rename copy delete string list set hash sorted set json hex binary base64 messagepack protobuf php pickle gzip zstd compressed copy as command")
        {
            SearchTitle = "Browse and edit Redis keys and values",
            Description = "Browse Redis keys as a tree, filter them, and edit strings, lists, sets, hashes and streams. View values as JSON, MessagePack or Hex, and set a TTL."
        },
        new("streams", "Working with data", "Streams", "Streams.svg",
            "Read, add and trim stream entries and manage consumer groups.", "xadd xrange xtrim consumer group pending xack xclaim")
        {
            SearchTitle = "Redis Streams viewer and consumer groups",
            Description = "View Redis Streams newest first, add and trim entries, and manage consumer groups: see pending entries, acknowledge them or claim them for another consumer."
        },
        new("pubsub", "Working with data", "Pub/Sub", "PubSub.svg",
            "Listen to channels and patterns live and publish messages.", "subscribe psubscribe publish channel pattern message")
        {
            SearchTitle = "Redis Pub/Sub viewer and publisher",
            Description = "Subscribe to Redis Pub/Sub channels and patterns, watch messages live, see every active channel on the server, and publish messages from a window."
        },
        new("console", "Working with data", "Console", "CMD.svg",
            "Run any Redis command with redis-cli style input and output.", "cli command blocking subscribe esc select suggestions autocomplete syntax history")
        {
            SearchTitle = "Redis console with autocomplete",
            Description = "Run Redis commands as in redis-cli, with suggestions for commands and key names and syntax hints as you type. Works over SSH tunnels and TLS."
        },
        new("import-export", "Working with data", "Import & Export", "ImportKeys.svg",
            "Move keys in and out as CSV, copy databases, and back up or restore.", "csv import export copy database backup restore settings")
        {
            SearchTitle = "Export and import Redis keys as CSV",
            Description = "Export Redis keys to CSV and import them back, copy or move keys between databases and servers, and start and check a background backup."
        },

        new("memory-analyzer", "Server", "Memory Analyzer", "MemoryAnalyzer.svg",
            "Find what uses your memory: prefixes, the biggest keys and totals per type.", "memory usage prefix biggest keys")
        {
            SearchTitle = "Find big Redis keys and memory usage",
            Description = "Find out what uses the memory in Redis: totals per key prefix, the 200 biggest keys, and keys without a TTL. It scans without blocking the server."
        },
        new("monitoring", "Server", "Monitoring & Admin", "Monitor.svg",
            "Live charts, server info and config, connected clients and the slow log.", "monitor info config clients slow log slowlog")
        {
            SearchTitle = "Redis monitoring, clients and slow log",
            Description = "Watch live charts of Redis commands, hit ratio, memory and network. View server info and configuration, connected clients and the slow log."
        },
        new("statistics", "Server", "Statistics", "Statistics.svg",
            "What the server has counted: commands, hit ratio, traffic, and the time and latency of every command.",
            "stats commandstats latency percentile p50 p99 calls hit ratio misses expired evicted keys rejected failed errors resetstat fork network")
        {
            SearchTitle = "Redis command statistics and latency",
            Description = "See Redis statistics in one window: hit ratio, expired and evicted keys, traffic, and calls, total time and p99 latency for every command."
        },

        new("settings", "App", "Settings & Themes", "Options.svg",
            "Options, fonts, categories, light and dark themes.", "options theme dark light font page size toolbar window layout dock category")
        {
            SearchTitle = "Settings, themes and window layout",
            Description = "Change the options, fonts, categories, toolbars and window layout of Remkeep Studio, and choose the light or dark theme."
        },
        new("security", "App", "Security & Updates", "Lock.svg",
            "Read-only connections, how passwords are kept, and updates.", "read-only update sha-256 password security privacy ssh agent")
        {
            SearchTitle = "Read-only Redis connections and passwords",
            Description = "Protect production with read-only Redis connections that refuse every change. How passwords are encrypted, how updates are checked, and what stays private."
        },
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
