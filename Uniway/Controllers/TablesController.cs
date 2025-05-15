using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class TablesController : Controller
    {
        [Route("Tables/Basic-Tables")]
        public IActionResult Basic_Tables()
        {
            return View();
        }

        [Route("Tables/Data-Tables")]
        public IActionResult Data_Tables()
        {
            return View();
        }
    }
}
