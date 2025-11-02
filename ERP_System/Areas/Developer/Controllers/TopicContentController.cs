using ERP_Model.Models;
using ERP_Services.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ERP_System.Areas.Developer.Controllers
{
    [Area("Developer")]
    public class TopicContentController : Controller
    {
        private readonly ITopicContentService _service;

        public TopicContentController(ITopicContentService service)
        {
            _service = service;
        }

        // ✅ Load view with dropdown + content list
        public IActionResult Index()
        {
            ViewData["TopicList"] = _service.GetAllTopics();       // Dropdown for TopicId
            ViewData["ContentList"] = _service.GetAllContents();   // List of contents
            return View(new TblTopicContent());
        }

        // ✅ Add new Content
        [HttpPost]
        public IActionResult Index(TblTopicContent content)
        {
            _service.AddContent(content);
            ViewData["msg"] = "Topic Content Added Successfully!";
            ModelState.Clear();

            ViewData["TopicList"] = _service.GetAllTopics();
            ViewData["ContentList"] = _service.GetAllContents();

            return View(new TblTopicContent());
        }

        // ✅ Get Content by Id (AJAX)
        public JsonResult GetById(int id)
        {
            var content = _service.GetContentById(id);
            return Json(content);
        }

        // ✅ Update Content (AJAX PUT)
        [HttpPut]
        public JsonResult Update([FromBody] TblTopicContent content)
        {
            _service.UpdateContent(content);
            return Json(new { success = true, message = "Topic Content Updated Successfully!" });
        }

        // ✅ Delete Content (AJAX POST)
        [HttpPost]
        public JsonResult Delete(int id)
        {
            _service.DeleteContent(id);
            return Json(new { success = true, message = "Topic Content Deleted Successfully!" });
        }
    }
}
