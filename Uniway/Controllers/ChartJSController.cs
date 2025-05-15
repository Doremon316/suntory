using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class ChartJSController : Controller
    {
        public IActionResult Area()
        {
            return View();
        }  
        public IActionResult Bar()
        {
            return View();
        }  
        public IActionResult Line()
        {
            return View();
        }  
        public IActionResult Other()
        {
            return View();
        }
    }
}
