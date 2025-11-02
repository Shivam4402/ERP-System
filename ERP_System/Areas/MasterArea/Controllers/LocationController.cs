using ERP_Model.Models;
using ERP_Services.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERP_System.Areas.MasterArea.Controllers
{
    [Area("MasterArea")]

    public class LocationController : Controller
    {

        private readonly ILocationService _service;
        private readonly ICityService _cityService;
        private readonly IStateService _stateService;

        public LocationController(ILocationService service, ICityService cityService, IStateService stateService)
        {
            _service = service;
            _cityService = cityService;
            _stateService = stateService;
        }

        public IActionResult Index()
        {
            ViewData["StateList"] = _stateService.GetAllStates();
            ViewData["LocationList"] = _service.GetAllLocation();
            ViewData["Cities"] = _cityService.GetAllCities();
            //ViewBag.city = new SelectList(_cityService.GetAllCities(), "CityId", "CityName");
            return View(new TblLocation());
        }

        [HttpPost]
        public IActionResult Index(TblLocation location)
        {
            
            _service.AddLocation(location);
            ViewData["msg"] = "Location Added Successfully!";
            ModelState.Clear();
            

            ViewData["StateList"] = _stateService.GetAllStates();
            ViewData["LocationList"] = _service.GetAllLocation();
            ViewData["Cities"] = _cityService.GetAllCities();

            return View(new TblLocation());
        }

        public JsonResult GetById(int id)
        {
            var location = _service.GetLocationById(id);
            return Json(location);
        }

        [HttpPost]
        public JsonResult Update([FromBody] TblLocation location)
        {
            _service.UpdateLocation(location);
            return Json(new { success = true, message = "Location Updated Successfully!" });
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            _service.DeleteLocation(id);
            return Json(new { success = true, message = "Location Deleted Successfully!" });
        }


        public JsonResult GetCityByStateId(int id)
        {
            var cities = _cityService.GetCitiesByStateId(id);
            return Json(cities);
        }

    }
}
