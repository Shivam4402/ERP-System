using ERP_Model.Models;
using ERP_Services.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using Mono.TextTemplating;

namespace ERP_System.Areas.MasterArea.Controllers
{
    [Area("MasterArea")]

    public class QualificationController : Controller
    {
        private readonly IQualificationService _service;
            
        public QualificationController(IQualificationService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            ViewData["QualificationList"] = _service.GetAllQualifications();
            return View();
        }


        [HttpPost]
        public IActionResult Index(TblQualification qualification)
        {
            
            
            _service.AddQualification(qualification);
            ViewData["msg"] = "Qualification Added Successfully!";
            ModelState.Clear();
            

            ViewData["QualificationList"] = _service.GetAllQualifications();
            return View();


        }


        public JsonResult GetById(int id)
        {
            var qualification= _service.GetQualificationById(id);
            return Json(qualification);
        
        }

        [HttpPost]
        public JsonResult Update([FromBody] TblQualification qualification)
        {
            _service.UpdateQualification(qualification);
            return Json(new { success = true, message = "Qualification Updated Successfully!" });
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            _service.DeleteQualification(id); 
            return Json(new { success = true, message = "Qualification Deleted Successfully!" });
        }


    }
}
