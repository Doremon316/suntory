using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class SocialFeedController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
