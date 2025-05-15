using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class WithPreloaderController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
