<img src="RemkeepStudio.Web/wwwroot/img/Remkeep.svg" alt="" width="64" />

# Remkeep Studio website

The website for [Remkeep Studio](https://github.com/remkeep-studio/remkeep-app), the free GUI for Redis® and Valkey on Windows and Linux: product pages, documentation and downloads. It is written with ASP.NET Core and published as static files on GitHub Pages.

![Remkeep Studio](RemkeepStudio.Web/wwwroot/img/og.png)

## Pages

| Address | Page | Comes from |
|---|---|---|
| `/` | Home: feature tour | `Views/Home/Index.cshtml` |
| `/download/` | Windows installer and Linux AppImage, with sizes and SHA-256 | The app's latest GitHub release |
| `/docs/`, `/docs/{page}/` | Documentation | `Docs/*.md`, listed in `Services/DocsCatalog.cs` |

## Working on it

Needs the .NET 10 SDK.

```
dotnet run --project RemkeepStudio.Web
```

opens the site on http://localhost:5080. Restart it after changing a view; styles and scripts only need a reload.

## Updating the docs

The user guide is kept here: pages in `RemkeepStudio.Web/Docs`, pictures in `RemkeepStudio.Web/wwwroot/img/docs`. A page refers to `images/name.png`; the files are `name-light.png` and `name-dark.png`, one for each theme. A new page also needs an entry in `Services/DocsCatalog.cs`.

## Publishing

```
dotnet run --project RemkeepStudio.Web -- --export _site --url https://example.github.io/folder
```

writes every page as static files, with links that work under that address. A broken link, anchor or picture fails the export. `.github/workflows/pages.yml` does this on every push to `main` and publishes the result on GitHub Pages; in the repository's settings, set **Pages → Source** to **GitHub Actions** once. After a new app release, start it by hand (Actions > Website > Run workflow), so the download page shows the new version and checksums.

## License

© Khvicha Gvalia. All rights reserved.

Redis is a registered trademark of Redis Ltd. Valkey is a trademark of LF Projects, LLC. Any use by Remkeep Studio is for referential purposes only and does not indicate any sponsorship, endorsement or affiliation.
