using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class PricingController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
