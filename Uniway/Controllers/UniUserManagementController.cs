using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class UniUserManagementController : Controller
    {
     
        [Route("UserManagement/user-account")]
        public IActionResult UserAccount()
        {
            return View();
        }
        [Route("UserManagement/user-position")]
        public IActionResult UserPosition()
        {
            return View();
        }
        [Route("UserManagement/position-menu")]
        public IActionResult PositionMenu()
        {
            return View();
        }


    }
}
