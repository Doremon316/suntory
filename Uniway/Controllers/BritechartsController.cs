using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class BritechartsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
