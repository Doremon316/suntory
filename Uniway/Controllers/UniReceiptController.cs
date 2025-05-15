using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class UniReceiptController : Controller
    {
     
        [Route("Receipt/Receipt-List")]
        public IActionResult Receipt_List()
        {
            return View();
        }
        [Route("Receipt/Create")]
        public IActionResult Receipt_Create()
        {
            return View();
        }
        [Route("Receipt/Modify")]
        public IActionResult Receipt_Modify()
        {
            return View();
        }


    }
}
