using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class AuthenticationController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
        public IActionResult Register()
        {
            return View();
        } 
        public IActionResult Logout()
        {
            return View();
        }


        [Route("Authentication/Login-2")]
        public IActionResult Login_2()
        {
            return View();
        }  
        [Route("Authentication/Register-2")]
        public IActionResult Register_2()
        {
            return View();
        }  
        [Route("Authentication/Logout-2")]
        public IActionResult Logout_2()
        {
            return View();
        }

        [Route("Authentication/Recover-Password")]
        public IActionResult Recover_Password()
        {
            return View();
        }
        [Route("Authentication/Recover-Password-2")]
        public IActionResult Recover_Password_2()
        {
            return View();
        } 
        
        [Route("Authentication/Lock-Screen")]
        public IActionResult Lock_Screen()
        {
            return View();
        }
        [Route("Authentication/Lock-Screen-2")]
        public IActionResult Lock_Screen_2()
        {
            return View();
        } 
        
        [Route("Authentication/Confirm-Mail")]
        public IActionResult Confirm_Mail()
        {
            return View();
        }
        [Route("Authentication/Confirm-Mail-2")]
        public IActionResult Confirm_Mail_2()
        {
            return View();
        }
    }
}
