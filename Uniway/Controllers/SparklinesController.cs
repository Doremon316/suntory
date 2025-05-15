using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class SparklinesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
