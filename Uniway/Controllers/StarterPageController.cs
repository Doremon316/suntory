using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class StarterPageController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
