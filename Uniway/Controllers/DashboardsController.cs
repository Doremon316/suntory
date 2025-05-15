using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class DashboardsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }  
        public IActionResult Analytics()
        {
            return View();
        }  
        public IActionResult Projects()
        {
            return View();
        }  
        public IActionResult CRM()
        {
            return View();
        }

        [Route("Dashboards/E-Wallet")]
        public IActionResult E_Wallet()
        {
            return View();
        }
    }
}
