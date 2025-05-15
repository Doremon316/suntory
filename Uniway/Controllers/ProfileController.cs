using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class ProfileController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
