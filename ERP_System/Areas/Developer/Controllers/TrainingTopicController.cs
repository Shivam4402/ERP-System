using ERP_Model.Models;
using ERP_Services.Services.Implementation;
using ERP_Services.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ERP_System.Areas.Developer.Controllers
{
    [Area("Developer")]

    public class TrainingTopicController : Controller
    {
        private readonly ITrainningTopics _service;

        public TrainingTopicController(ITrainningTopics service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            ViewBag.Topics = _service.GetAllTopics();
            return View();

        }

        [HttpPost]
        public IActionResult Index(TblTrainingTopic topic)
        {
            _service.AddTopic(topic);
            ViewBag.Msg = "Training Topic Added Successfully!";
            ModelState.Clear();

            ViewBag.Topics = _service.GetAllTopics();
            return View(new TblTrainingTopic());
        }

        public JsonResult GetById(int id)
        {
            var topic = _service.GetTrainingTopicById(id);
            return Json(topic);
        }

        [HttpPut]
        public JsonResult Update([FromBody] TblTrainingTopic topic)
        {
            _service.UpdateTopic(topic);
            return Json(new { success = true, message = "Topic Updated Successfully!" });
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            _service.DeleteTopic(id);
            return Json(new { success = true, message = "Topic Deleted Successfully!" });
        }






    }
}
