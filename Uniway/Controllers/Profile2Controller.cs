using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class Profile2Controller : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
