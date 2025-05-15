using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class ProjectsController : Controller
    {
        public IActionResult List()
        {
            return View();
        }   
        public IActionResult Details()
        {
            return View();
        }   
        public IActionResult Gantt()
        {
            return View();
        }

        [Route("Projects/Create-Project")]
        public IActionResult Create_Project()
        {
            return View();
        }
    }
}
