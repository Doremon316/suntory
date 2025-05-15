using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class UniJobController : Controller
    {
     
        [Route("Job/Job-List")]
        public IActionResult Job_List()
        {
            return View();
        }
        [Route("Job/Create")]
        public IActionResult Job_Create()
        {
            return View();
        }
        [Route("Job/Modify")]
        public IActionResult Job_Modify()
        {
            return View();
        }


    }
}
