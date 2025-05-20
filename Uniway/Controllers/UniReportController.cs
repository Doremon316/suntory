using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class UniReportController : Controller
    {
     
        [Route("Report/Report-001")]
        public IActionResult Report_001()
        {
            return View();
        }
     
    }
}
