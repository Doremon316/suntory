using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class TasksController : Controller
    {

        public IActionResult List()
        {
            return View();
        }
        public IActionResult Details()
        {
            return View();
        }


        [Route("Tasks/Kanban-Board")]
        public IActionResult Kanban_Board()
        {
            return View();
        }
    }
}
