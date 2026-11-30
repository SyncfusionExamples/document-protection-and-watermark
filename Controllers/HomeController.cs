using DocumentProtectionWatermark.Models;
using Microsoft.AspNetCore.Mvc;

namespace DocumentProtectionWatermark.Controllers;

public class HomeController : Controller
{
    [Route("")]
    public IActionResult Index() => Redirect(Url.Content("~/" + FeatureCatalog.All[0].Id));

    [Route("{id}")]
    public IActionResult Feature(string id)
    {
        var f = FeatureCatalog.Find(id);
        return f is null ? NotFound() : View(f);
    }
}
