using ERP_Model.Models;
using ERP_Services.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ERP_System.Areas.MasterArea.Controllers
{
    [Area("MasterArea")]

    public class StateController : Controller
    {
        private readonly IStateService _service;

        public StateController(IStateService service)
        {
            _service = service;
        }


        public IActionResult Index()
        {
            ViewData["StatesList"] = _service.GetAllStates();
            return View(new TblState());
        }

        [HttpPost]
        public IActionResult Index(TblState state)
        {

            
            
                _service.AddState(state);
                ViewData["msg"] = "State Added Successfully!";
                ModelState.Clear();
            

            ViewData["StatesList"] = _service.GetAllStates();
            return View(new TblState());
        }

        public JsonResult GetById(int id)
        {
            var state = _service.GetStateById(id);
            return Json(state);
        }

        [HttpPost]
        public JsonResult Update([FromBody] TblState state)
        {
            _service.UpdateState(state);
            return Json(new { success = true, message = "State Updated Successfully!" });
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            _service.DeleteState(id);
            return Json(new { success = true, message = "State Deleted Successfully!" });
        }
    }
}
