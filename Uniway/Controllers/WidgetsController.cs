using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class WidgetsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
