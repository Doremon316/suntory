using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class CalendarController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
