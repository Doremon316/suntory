using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class UniDashboardsController : Controller
    {
        [Route("Uniboards/Index")]
        public IActionResult Index()
        {
            return View();
        }  
    }
}
