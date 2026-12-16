using Microsoft.AspNetCore.Mvc;

namespace RemkeepStudio.Web.Controllers;

public class HomeController : Controller
{
    [Route("/")]
    public IActionResult Index() => View();

    [Route("download")]
    public IActionResult Download() => View();

    /// <summary>Exported as 404.html, which GitHub Pages shows for an address that does not exist.</summary>
    [Route("not-found")]
    public IActionResult Missing() => View();
}
