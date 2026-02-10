using Asp.net_Core_2024_07D.Models; 
using Microsoft.AspNetCore.Mvc;



namespace Asp.net_Core_2024_07D.Controllers
{
    public class VoucherController : Controller

    {
        
        [HttpGet]
        public IActionResult Create( )
        {
            
            return View();
        }

        [HttpPost]
        public IActionResult Create(Voucher model)
        {
            model.Id = 1;
            model.Status = "Paid";
            ViewBag.Message = "Fee Voucher Generated Successfully";
            ViewBag.ShowPreview = true;
            ViewBag.PreviewData = model;

            ModelState.Clear();

            return View(new Voucher());
        }

    }
}
