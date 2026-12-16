using RemkeepStudio.Web.Services;

// dotnet run                                    the site on http://localhost:5080, for working on it
// dotnet run -- --export <folder> [--url <url>] the same pages written as static files, for GitHub Pages

var builder = WebApplication.CreateBuilder(args);
var export = builder.Configuration["export"];

builder.Services.AddControllersWithViews();

if (export is not null)
{
    builder.WebHost.UseUrls("http://127.0.0.1:0"); // any free port, only for the exporter
    builder.Logging.SetMinimumLevel(LogLevel.Warning);
}

Site.Url = (builder.Configuration["url"] ?? builder.Configuration["SiteUrl"]).TrimEnd('/');
Site.Content = builder.Environment.ContentRootPath;
Site.Release = await GitHubRelease.Latest();

if (export is not null && Site.Release is null)
{
    Console.Error.WriteLine("The latest release could not be read from GitHub, so the download page would be incomplete.");
    return 1;
}

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.MapControllers();

if (export is null)
{
    await app.RunAsync();
    return 0;
}

await app.StartAsync();
var errors = await new StaticExport(new Uri(app.Urls.First()), Path.GetFullPath(export)).Run();
await app.StopAsync();

foreach (var error in errors)
{
    Console.Error.WriteLine(error);
}

return errors.Count == 0 ? 0 : 1;
