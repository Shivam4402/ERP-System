using ERP_Model.Models;
using ERP_Services.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ERP_System.Areas.MasterArea.Controllers
{
    [Area("MasterArea")]

    public class ExamLevelController : Controller
    {
        private readonly IExamLevelService _service;

        public ExamLevelController(IExamLevelService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            ViewData["ExamLevelList"] = _service.GetAllExamLevels();
            return View(new TblExamLevel());
        }

        [HttpPost]
        public IActionResult Index(TblExamLevel examLevel)
        {
            _service.AddExamLevel(examLevel);
            ViewData["msg"] = "ExamLevel Added Successfully!";
            ModelState.Clear();


            ViewData["ExamLevelList"] = _service.GetAllExamLevels();
            return View(new TblExamLevel());
        }


        public JsonResult GetById(int id)
        {
            var examLevel = _service.GetExamLevelById(id);
            return Json(examLevel);
        }

        [HttpPut]
        public JsonResult Update([FromBody] TblExamLevel examLevel)
        {
            _service.UpdateExamLevel(examLevel);
            return Json(new { success = true, message = "ExamLevel Updated Successfully!" });
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            _service.DeleteExamLevel(id);
            return Json(new { success = true, message = "ExamLevel Deleted Successfully!" });
        }
    }
}
