using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
    public class MasterController : Controller
    {
        private readonly IConfiguration _configuration;

        public MasterController(IConfiguration configuration)
        {
            _configuration = configuration;
            
        }

        public IActionResult Products()
        {
            return View();
        }

        [Route("Master/Products-Details")]
        public IActionResult Products_Details()
        {
            return View();
        }  
        public IActionResult Orders()
        {
            return View();
        }

        public IActionResult User()
        {
          
            return View();
        }
        public IActionResult Customers()
        {
            return View();
        }

        public IActionResult Supplier()
        {
            return View();
        }

        public IActionResult Tarif()
        {
            return View();
        }

        public IActionResult ContainerType()
        {
            return View();
        }

        public IActionResult Employee()
        {
            return View();
        }

        public IActionResult Cars()
        {
            return View();
        }

        public IActionResult Tails()
        {
            return View();
        }

        public IActionResult Locations()
        {
            return View();
        }

        public IActionResult Unit()
        {
            return View();
        }

        public IActionResult Checkout()
        {
            return View();
        }  

        public IActionResult Sellers()
        {
            return View();
        }

        [Route("Master/Order-Details")]
        public IActionResult Order_Details()
        {
            return View();
        }
        [Route("Master/Shopping-Cart")]
        public IActionResult Shopping_Cart()
        {
            return View();
        }

    }
}
