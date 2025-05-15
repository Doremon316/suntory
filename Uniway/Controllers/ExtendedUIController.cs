using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class ExtendedUIController : Controller
    {
        public IActionResult Dragula()
        {
            return View();
        }

        [Route("ExtendedUI/Range-Slider")]
        public IActionResult Range_Slider()
        {
            return View();
        }

        public IActionResult Ratings()
        {
            return View();
        }
        public IActionResult Scrollbar()
        {
            return View();
        }
        public IActionResult Scrollspy()
        {
            return View();
        }
        public IActionResult Treeview()
        {
            return View();
        }
    }
}
