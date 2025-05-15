using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class IconsController : Controller
    {
        [Route("Icons/Remix-Icons")]
        public IActionResult Remix_Icons()
        {
            return View();
        }
        public IActionResult Unicons()
        {
            return View();
        } 
        public IActionResult Lucide()
        {
            return View();
        }
        [Route("Icons/Material-Design")]
        public IActionResult Material_Design()
        {
            return View();
        }
    }
}
