using Microsoft.AspNetCore.Mvc;
using RemkeepStudio.Web.Services;

namespace RemkeepStudio.Web.Controllers;

public class DocsController : Controller
{
    /// <summary>The text of every docs page, for the search box. The export saves it as a file.</summary>
    [Route("docs/search.json")]
    public IActionResult Search() => Json(DocsRenderer.SearchIndex());

    [Route("docs/{slug?}")]
    public IActionResult Index(string slug)
    {
        var doc = DocsCatalog.Find(slug);

        if (doc is null)
        {
            return NotFound();
        }

        // /docs/getting-started/ and /docs/ are the same page; keep one address.
        return slug is not null && doc.Slug == DocsCatalog.Home ? RedirectPermanent(doc.Url) : View(doc);
    }
}
