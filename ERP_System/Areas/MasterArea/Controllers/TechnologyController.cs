using ERP_Model.Models;
using ERP_Services.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ERP_System.Areas.MasterArea.Controllers
{
    [Area("MasterArea")]
    public class TechnologyController : Controller
    {
        private readonly ITechnologyService _service;

        public TechnologyController(ITechnologyService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            ViewData["TechnologyList"] = _service.GetAllTechnologies();
            return View(new TblTechnology());
        }

        [HttpPost]
        public IActionResult Index(TblTechnology technology)
        {
            _service.AddTechnology(technology);
            ViewData["msg"] = "Technology Added Successfully!";
            ModelState.Clear();

            ViewData["TechnologyList"] = _service.GetAllTechnologies();
            return View(new TblTechnology());
        }

        public JsonResult GetById(int id)
        {
            var technology = _service.GetTechnologyById(id);
            return Json(technology);
        }

        [HttpPost]
        public JsonResult Update([FromBody] TblTechnology technology)
        {
            _service.UpdateTechnology(technology);
            return Json(new { success = true, message = "Technology Updated Successfully!" });
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            _service.DeleteTechnology(id);
            return Json(new { success = true, message = "Technology Deleted Successfully!" });
        }
    }
}
