using ERP_Model.Models;
using ERP_Services.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ERP_System.Areas.MasterArea.Controllers
{
    [Area("MasterArea")]
    public class GenderController : Controller
    {
        private readonly IGenderService _service;

        public GenderController(IGenderService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            ViewData["GenderList"] = _service.GetAllGenders();
            return View(new TblGender());
        }

        [HttpPost]
        public IActionResult Index(TblGender gender)
        {
            //gender.Flag = 1;
            _service.AddGender(gender);
            ViewData["msg"] = "Gender Added Successfully!";
            ModelState.Clear();
            ViewData["GenderList"] = _service.GetAllGenders();
            return View(new TblGender());
        }

        public JsonResult GetById(int id)
        {
            var gender = _service.GetGenderById(id);
            return Json(gender);
        }

        [HttpPut]
        public JsonResult Update([FromBody] TblGender gender)
        {
            _service.UpdateGender(gender);
            return Json(new { success = true, message = "Gender Updated Successfully!" });
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            _service.DeleteGender(id);
            return Json(new { success = true, message = "Gender Deleted Successfully!" });
        }
    }

}
