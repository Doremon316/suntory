using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class EmailController : Controller
    {
        public IActionResult Inbox()
        {
            return View();
        }

        [Route("Email/Read-Email")]
        public IActionResult Read_Email()
        {
            return View();
        }
    }
}
