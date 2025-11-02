using ERP_Model.Models;
using ERP_Services.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ERP_System.Areas.MasterArea.Controllers
{
    [Area("MasterArea")]
    public class FeeModeController : Controller
    {
        private readonly IFeeModeService _service;

        public FeeModeController(IFeeModeService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            ViewData["FeeModeList"] = _service.GetAllFeeModes();
            return View(new TblFeeMode());
        }

        [HttpPost]
        public IActionResult Index(TblFeeMode feeMode)
        {

            _service.AddFeeMode(feeMode);
            ViewData["msg"] = "Fee Mode Added Successfully!";
            ModelState.Clear();


            ViewData["FeeModeList"] = _service.GetAllFeeModes();
            return View(new TblFeeMode());


        }

        public JsonResult GetById(int id)
        {
            var feeMode = _service.GetFeeModeById(id);
            return Json(feeMode);
        }

        [HttpPost]
        public JsonResult Update([FromBody] TblFeeMode feeMode)
        {
            _service.UpdateFeeMode(feeMode);
            return Json(new { success = true, message = "Fee Mode Updated Successfully!" });
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            _service.DeleteFeeMode(id);
            return Json(new { success = true, message = "Fee Mode Deleted Successfully!" });
        }
    }

}
