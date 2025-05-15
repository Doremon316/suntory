using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class FileManagerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
