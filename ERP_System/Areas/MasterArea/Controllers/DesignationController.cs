using ERP_Model.Models;
using ERP_Services.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ERP_System.Areas.MasterArea.Controllers
{
    [Area("MasterArea")]
    public class DesignationController : Controller
    {
        private readonly IDesignationService _service;

        public DesignationController(IDesignationService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            ViewData["DesignationList"] = _service.GetAllDesignations();
            return View(new TblDesignation());
        }

        [HttpPost]
        public IActionResult Index(TblDesignation designation)
        {
            _service.AddDesignation(designation);
            ViewData["msg"] = "Designation Added Successfully!";
            ModelState.Clear();


            ViewData["DesignationList"] = _service.GetAllDesignations();
            return View(new TblDesignation());
        }


        public JsonResult GetById(int id)
        {
            var designation = _service.GetDesignationById(id);
            return Json(designation);
        }

        [HttpPut]
        public JsonResult Update([FromBody] TblDesignation designation)
        {
            _service.UpdateDesignation(designation);
            return Json(new { success = true, message = "Designation Updated Successfully!" });
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            _service.DeleteDesignation(id);
            return Json(new { success = true, message = "Designation Deleted Successfully!" });
        }
    }
}
