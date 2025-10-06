using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class UniBillController : Controller
    {
     
        [Route("Bill/Bill-List")]
        public IActionResult Bill_List()
        {
            return View();
        }
        [Route("Bill/Create")]
        public IActionResult Bill_Create([FromQuery] long? id, [FromQuery] long? customerId)
        {
            ViewData["editBillId"] = id ?? -1;
            ViewData["customerId"] = customerId ?? -1;
            return View();
        }
        [Route("Bill/Modify")]
        public IActionResult Bill_Modify()
        {
            return View();
        }


    }
}
