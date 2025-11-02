using ERP_Model.Models;
using ERP_Services.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ERP_System.Areas.MasterArea.Controllers
{
    [Area("MasterArea")]

    public class CityController : Controller
    {
        private readonly ICityService _cityService;
        private readonly IStateService _stateService;

        public CityController(ICityService cityService, IStateService stateService)
        {
            _cityService = cityService;
            _stateService = stateService;
        }

        public IActionResult Index()
        {
            ViewData["CityList"] = _cityService.GetAllCities();
            ViewData["States"] = _stateService.GetAllStates();
            return View(new TblCity());
        }

        [HttpPost]
        public IActionResult Index(TblCity city)
        {
            
                _cityService.AddCity(city);
                ViewData["msg"] = "City Added Successfully!";
            

            ViewData["CityList"] = _cityService.GetAllCities();
            ViewData["States"] = _stateService.GetAllStates();
            return View(new TblCity());
        }

        public JsonResult GetById(int id)
        {
            var city = _cityService.GetCityById(id);
            return Json(city);
        }

        [HttpPost]
        public JsonResult Update([FromBody] TblCity city)
        {
            _cityService.UpdateCity(city);
            return Json(new { success = true, message = "City Updated Successfully!" });
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            _cityService.DeleteCity(id);
            return Json(new { success = true, message = "City Deleted Successfully!" });
        }

    }
}
    