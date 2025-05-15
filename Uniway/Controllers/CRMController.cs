using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class CRMController : Controller
    {
        public IActionResult Projects()
        {
            return View();
        }
        [Route("CRM/Orders-List")]
        public IActionResult Orders_List()
        {
            return View();
        }
        public IActionResult Clients()
        {
            return View();
        } 
        public IActionResult Management()
        {
            return View();
        }
     
    }
}
