using ERP_Model.Models;
using ERP_Services.Services.Implementation;
using ERP_Services.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ERP_System.Areas.MasterArea.Controllers
{
    [Area("Developer")]

    public class TrainingCourseController : Controller
    {
        private readonly ITrainingCourseService _service;
        private readonly ITechnologyService technologyservice;

        public TrainingCourseController(ITrainingCourseService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            ViewData["TechnologyList"] = _service.GetAllTechnologies();
            ViewData["CourseList"] = _service.GetAllCourses();
            return View(new TblTrainingCourse());
        }

        [HttpPost]
        public IActionResult Index(TblTrainingCourse course)
        {
            _service.AddCourse(course);
            ViewData["msg"] = "Training Course Added Successfully!";
            ModelState.Clear();

            ViewData["TechnologyList"] = _service.GetAllTechnologies();
            ViewData["CourseList"] = _service.GetAllCourses();
            return View(new TblTrainingCourse());
        }

        public JsonResult GetById(int id)
        {
            var course = _service.GetCourseById(id);
            return Json(course);
        }

        [HttpPut]
        public JsonResult Update([FromBody] TblTrainingCourse course)
        {
            _service.UpdateCourse(course);
            return Json(new { success = true, message = "Course Updated Successfully!" });
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            _service.DeleteCourse(id);
            return Json(new { success = true, message = "Course Deleted Successfully!" });
        }

        public JsonResult GetTrainingCourse()
        {
            //List<TblTrainingCourse> tct = new List<TblTrainingCourse>();

            //foreach (TblTrainingCourse t in _service.GetAllCourses())
            //{
            //    TblTechnology tt = technologyservice.GetTechnologyById(t.TechnologyId);
            //    tt.TblTrainingCourses.Clear();
            //    t.Technology = tt;
            //    tct.Add(t);
            //}

            List<TblTrainingCourse> tct = _service.GetAllCourses();

            return Json(tct);
        }




    }
}
