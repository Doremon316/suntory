using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class ErrorController : Controller
    {
    
        [Route("Error/Error-404")]
        public IActionResult Error_404()
        {
            return View();
        }

        [Route("Error/Error-404-alt")]
        public IActionResult Error_404_alt()
        {
            return View();
        }

        [Route("Error/Error-500")]
        public IActionResult Error_500()
        {
            return View();
        }
    }
}
