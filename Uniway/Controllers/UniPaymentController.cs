using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class UniPaymentController : Controller
    {
     
        [Route("Payment/Payment-Trans-List")]
        public IActionResult Payment_Trans_List()
        {
            return View();
        }
        [Route("Payment/Trans-Create")]
        public IActionResult Payment_Trans_Create()
        {
            return View();
        }

        [Route("Payment/Payment-Comm-List")]
        public IActionResult Payment_Comm_List()
        {
            return View();
        }

        [Route("Payment/Comm-Create")]
        public IActionResult Payment_Comm_Create()
        {
            return View();
        }

        [Route("Payment/Payment-Supp-List")]
        public IActionResult Payment_Supp_List()
        {
            return View();
        }

        [Route("Payment/Supp-Create")]
        public IActionResult Payment_Supp_Create()
        {
            return View();
        }

        [Route("Payment/Payment-tv50-List")]
        public IActionResult Payment_tv50_List()
        {
            return View();
        }

        [Route("Payment/tv50-Create")]
        public IActionResult Payment_tv50_Create()
        {
            return View();
        }



    }
}
