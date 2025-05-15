using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class LayoutsController : Controller
    {
        public IActionResult Horizontal()
        {
            return View();
        }
        public IActionResult Detached()
        {
            return View();
        }
        [Route("Layouts/Hover-Menu")]
        public IActionResult Hover_Menu()
        {
            return View();
        }  
        [Route("Layouts/Full-View")]
        public IActionResult Full_View()
        {
            return View();
        } 
        [Route("Layouts/Fullscreen-View")]
        public IActionResult Fullscreen_View()
        {
            return View();
        }
        public IActionResult Compact()
        {
            return View();
        }
        [Route("Layouts/Icon-View")]
        public IActionResult Icon_View()
        {
            return View();
        }
    }
}
