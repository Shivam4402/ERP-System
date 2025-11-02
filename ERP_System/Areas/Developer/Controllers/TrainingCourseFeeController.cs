using ERP_Model.Models;
using ERP_Services.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ERP_System.Areas.Developer.Controllers
{
    [Area("Developer")]
    public class TrainingCourseFeeController : Controller
    {
        private readonly ITrainingCourseFeeService _service;

        public TrainingCourseFeeController(ITrainingCourseFeeService service)
        {
            _service = service;
        }

        // ✅ Load Index with dropdowns + fee list
        public IActionResult Index()
        {
            ViewData["CourseList"] = _service.GetAllCourses();       // Dropdown for CourseId
            ViewData["FeeModeList"] = _service.GetAllFeeModes();     // Dropdown for FeeModeId
            ViewData["CourseFeeList"] = _service.GetAllCourseFees(); // List of existing CourseFees
            return View(new TblTrainingCourseFee());
        }
        
        // ✅ Add new Course Fee
        [HttpPost]
        public IActionResult Index(TblTrainingCourseFee fee)
        {
            _service.AddCourseFee(fee);
            ViewData["msg"] = "Training Course Fee Added Successfully!";
            ModelState.Clear();

            ViewData["CourseList"] = _service.GetAllCourses();
            ViewData["FeeModeList"] = _service.GetAllFeeModes();
            ViewData["CourseFeeList"] = _service.GetAllCourseFees();

            return View(new TblTrainingCourseFee());
        }

        // ✅ Get Course Fee by Id (AJAX)
        public JsonResult GetById(int id)
        {
            var fee = _service.GetCourseFeeById(id);
            return Json(fee);
        }

        // ✅ Update Course Fee (AJAX PUT)
        [HttpPut]
        public JsonResult Update([FromBody] TblTrainingCourseFee fee)
        {
            _service.UpdateCourseFee(fee);
            return Json(new { success = true, message = "Course Fee Updated Successfully!" });
        }

        // ✅ Delete Course Fee (AJAX POST)
        [HttpPost]
        public JsonResult Delete(int id)
        {
            _service.DeleteCourseFee(id);
            return Json(new { success = true, message = "Course Fee Deleted Successfully!" });
        }
    }
}
