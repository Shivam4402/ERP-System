using ERP_Model.Models;
using ERP_Services.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ERP_System.Areas.MasterArea.Controllers
{
    [Area("MasterArea")]

    public class SpecializationController : Controller
    {
        private readonly ISpecializationService _service;
        private readonly IQualificationService _qualificationService;

        public SpecializationController(ISpecializationService service, IQualificationService qualificationService)
        {
            _service = service;
            _qualificationService = qualificationService;
        }

        public IActionResult Index()
        {
            ViewData["SpecializationList"] = _service.GetAllSpecializations();
            ViewData["Qualifications"] = _qualificationService.GetAllQualifications();
            return View(new TblSpecialization());
        }


        [HttpPost]
        public IActionResult Index(TblSpecialization specialization)
        {
            _service.AddSpecialization(specialization);
            ViewData["msg"] = "Specialization Added Successfully!";
            ViewData["SpecializationList"] = _service.GetAllSpecializations();
            ViewData["Qualifications"] = _qualificationService.GetAllQualifications();
            return View(new TblSpecialization());
        }

        public JsonResult GetById(int id)
        {
            var specialization = _service.GetSpecializationById(id);
            return Json(specialization);
        }

        [HttpPost]
        public JsonResult Update([FromBody] TblSpecialization specialization)
        {
            _service.UpdateSpecialization(specialization);
            return Json(new { success = true, message = "Specialization Updated Successfully!" });
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            _service.DeleteSpecialization(id);
            return Json(new { success = true, message = "Specialization Deleted Successfully!" });
        }
    }

}
