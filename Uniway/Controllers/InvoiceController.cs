using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class InvoiceController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
