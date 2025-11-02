using ERP_Model.Models;
using ERP_Services.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ERP_System.Areas.MasterArea.Controllers
{
    [Area("MasterArea")]
    public class LeadSourceController : Controller
    {
        private readonly ILeadSourceService _service;

        public LeadSourceController(ILeadSourceService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            ViewData["LeadSourceList"] = _service.GetAllLeadSources();
            return View(new TblLeadSource());
        }

        [HttpPost]
        public IActionResult Index(TblLeadSource leadSource)
        {
            
            
                _service.AddLeadSource(leadSource);
                ViewData["msg"] = "Lead Source Added Successfully!";
                ModelState.Clear();
            

            ViewData["LeadSourceList"] = _service.GetAllLeadSources();
            return View(new TblLeadSource());
        }

        public JsonResult GetById(int id)
        {
            var leadSource = _service.GetLeadSourceById(id);
            return Json(leadSource);
        }

        [HttpPost]
        public JsonResult Update([FromBody] TblLeadSource leadSource)
        {
            _service.UpdateLeadSource(leadSource);
            return Json(new { success = true, message = "Lead Source Updated Successfully!" });
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            _service.DeleteLeadSource(id);
            return Json(new { success = true, message = "Lead Source Deleted Successfully!" });
        }
    }

}
