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
        public IActionResult Bill_Create()
        {
            return View();
        }
        [Route("Bill/Modify")]
        public IActionResult Bill_Modify()
        {
            return View();
        }


    }
}
