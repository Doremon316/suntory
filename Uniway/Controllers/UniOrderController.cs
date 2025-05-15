using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class UniOrderController : Controller
    {
     
        [Route("Order/Orders-List")]
        public IActionResult Orders_List()
        {
            return View();
        }
        [Route("Order/Create-Order")]
        public IActionResult Create_Order()
        {
            return View();
        }
        [Route("Order/Modify-Order")]
        public IActionResult Modify_Order()
        {
            return View();
        }


    }
}
