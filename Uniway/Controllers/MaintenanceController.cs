using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class MaintenanceController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
