using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class TimelineController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
