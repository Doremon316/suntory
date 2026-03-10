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

        [Route("Report/TransportVolumeSummary")]
        public IActionResult TransportVolumeSummary()
        {
            return View();
        }

        [Route("Report/SaleReportSummary")]
        public IActionResult SaleReportSummary()
        {
            return View();
        }

        [Route("Report/TransportAnnualDashboard")]
        public IActionResult TransportAnnualDashboard()
        {
            return View();
        }

        [Route("Report/CustomerJobMonthly")]
        public IActionResult CustomerJobMonthly()
        {
            return View();
        }


    }
}
