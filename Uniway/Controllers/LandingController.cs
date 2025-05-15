using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class LandingController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
