using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class UniInvoiceController : Controller
    {
     
        [Route("Invoice/Invoice-List")]
        public IActionResult Invoice_List()
        {
            return View();
        }
        [Route("Invoice/Create")]
        public IActionResult Invoice_Create()
        {
            return View();
        }
        [Route("Invoice/Modify")]
        public IActionResult Invoice_Modify()
        {
            return View();
        }


    }
}
