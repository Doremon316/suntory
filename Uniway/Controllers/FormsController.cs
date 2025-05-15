using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class FormsController : Controller
    {
        [Route("Forms/Basic-Elements")]
        public IActionResult Basic_Elements()
        {
            return View();
        }

        [Route("Forms/Form-Advanced")]
        public IActionResult Form_Advanced()
        {
            return View();
        }

        public IActionResult Validation()
        {
            return View();
        }
        public IActionResult Wizard()
        {
            return View();
        }

        [Route("Forms/File-Uploads")]
        public IActionResult File_Uploads()
        {
            return View();
        }

        public IActionResult Editors()
        {
            return View();
        }
    }
}
