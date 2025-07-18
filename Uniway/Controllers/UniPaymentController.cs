using Microsoft.AspNetCore.Mvc;

namespace Hyper.Controllers
{
       [Route("payment")]
    public class UniPaymentController : Controller
    {

        [HttpGet("trans-list")]
        public IActionResult TransList()
        {
            return View("Payment_Trans_List");
        }  

        [HttpGet("trans-create")]
        public IActionResult CreateTrans()
        {
            return  View("Payment_Trans_Create");
        }

        [HttpGet("comm-list")]
        public IActionResult CommList()
        {
            return View("Payment_Comm_List");
        }

        [HttpGet("comm-create")]
        public IActionResult CreateComm()
        {
            return View("Payment_Comm_Create");
        }
        // แค่คืน View (ไม่ต้องดึง model ในฝั่ง Server)
        [HttpGet("comm-edit/{id:int}")]
        public IActionResult EditComm(int id)
        {
            // ส่ง id ลงใน View ผ่าน ViewData หรือฝังใน Tag (ดูข้อถัดไป)
            ViewData["commPaymentId"] = id;
            return View("Payment_Comm_Create");
        }

        [HttpGet("supp-list")]
        public IActionResult SuppList()
       {
            return View("Payment_Supp_List");
        }
        [HttpGet("supp-create")]
        public IActionResult CreateSupp()
        {
            return  View("Payment_Supp_Create");
        }
        // แค่คืน View (ไม่ต้องดึง model ในฝั่ง Server)
        [HttpGet("supp-edit/{id:int}")]
        public IActionResult EditSupp(int id)
        {
            // ส่ง id ลงใน View ผ่าน ViewData หรือฝังใน Tag (ดูข้อถัดไป)
            ViewData["suppPaymentId"] = id;
            return View("Payment_Supp_Create");
        }
        //[HttpGet("supp-edit")]                    // จับ /payment/supp-edit
        //public IActionResult EditSupp([FromQuery] int id)
        //{
        //    if (id <= 0) return BadRequest();

        //    var model = _supplierService.GetById(id);
        //    if (model == null) return NotFound();

        //    return View("Payment_Supp_Create", model);
        //}
        [HttpGet("tv50-list")]
        public IActionResult Tv50List()
        {
            return  View("Payment_tv50_List");
        }
        [HttpGet("tv50-create")]
        public IActionResult CreateTv50()
          {
            return View("Payment_tv50_Create");
        }
    

    }
}
