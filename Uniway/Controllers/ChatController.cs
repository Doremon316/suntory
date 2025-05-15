using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class ChatController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
