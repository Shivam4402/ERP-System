using ERP_Model.Models;
using ERP_Services.Services.Implementation;
using ERP_Services.Services.Interface;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using iText.Html2pdf;
using iText.Kernel.Pdf;

namespace ERP_System.Areas.Developer.Controllers
{
    [Area("Developer")]
    public class TrainingCourseTopicController : Controller
    {
        ITrainingCourseTopicService courseTopicService;
        ITrainingCourseService courseService;
        ITrainningTopics topicService;
        ITrainingCourseFeeService courseFeeService;
        IFeeModeService feeModeService;
        private readonly IRazorViewToStringRenderer _razorViewToStringRenderer;

        public TrainingCourseTopicController(IFeeModeService feeModeService, ITrainingCourseFeeService courseFeeService, ITrainingCourseService courseService, ITrainningTopics topicService, ITrainingCourseTopicService courseTopicService, IRazorViewToStringRenderer razorViewToStringRenderer)
        {
            this.courseService = courseService;
            this.topicService = topicService;
            this.courseTopicService = courseTopicService;
            this.courseFeeService = courseFeeService;
            this.feeModeService = feeModeService;
            _razorViewToStringRenderer = razorViewToStringRenderer;
        }

        public IActionResult Index()
        {

            //List<Tbltrainingcourse> lst = courseservice.GetAllTrainingCourse();

            List<TblTrainingCourse> lst = GetAllCourses();

            ViewData["topic"] = GetAllTopics();
            ViewData["coursedetails"] = GetAllCourses();


            return View(lst);
        }




        public List<TblTrainingCourse> GetAllCourses()
        {
            List<TblTrainingCourse> lst = new List<TblTrainingCourse>();
            foreach (TblTrainingCourse t in courseService.GetAllCourses().ToList())
            {
                List<TblTrainingCourseTopic> topics = new List<TblTrainingCourseTopic>();
                List<TblTrainingCourseTopic> lsttopics = courseTopicService.GetAllCourseTopic().ToList().Where(e => e.CourseId.Equals(t.CourseId)).ToList();
                foreach (TblTrainingCourseTopic tp in lsttopics)
                {
                    var topic = topicService.GetAllTopics()
                                            .FirstOrDefault(e => e.TopicId == tp.TopicId);

                    if (topic != null)
                    {
                        tp.Topic = topic;   // attach real topic object
                    }
                    topics.Add(tp);
                }
                t.TblTrainingCourseTopics = topics;

                List<TblTrainingCourseFee> fee = courseFeeService.GetAllCourseFees().ToList().Where(e => e.CourseId == t.CourseId).ToList();
                t.TblTrainingCourseFees = fee;
                lst.Add(t);
            }
            return lst;
        }


        public List<TopicModel> GetAllTopics()
        {
            List<TopicModel> lst = new List<TopicModel>();
            foreach (TblTrainingTopic t in topicService.GetAllTopics().ToList())
            {
                TopicModel tp = new TopicModel()
                {
                    TopicId = t.TopicId,
                    TopicName = t.TopicName,
                    IsSelected = false
                };
                lst.Add(tp);
            }
            return lst;
        }


        public JsonResult GetFeeModes()
        {
            List<TblFeeMode> fm = feeModeService.GetAllFeeModes();

            return Json(fm);
        }



        [HttpPost]
        public IActionResult Index(int course_id, List<TopicModel> topics)
        {
            foreach (TopicModel topic in topics)
            {
                if (topic.IsSelected)
                {
                    TblTrainingCourseTopic cp = new TblTrainingCourseTopic()
                    {
                        CourseId = course_id,
                        TopicId = topic.TopicId,
                        Flag = 0
                    };
                    courseTopicService.AddCourseTopic(cp);


                }
            }
            List<TblTrainingCourse> lst = GetAllCourses();
            ViewBag.msg = "Course Topics Added Successfully";
            ViewData["topic"] = GetAllTopics();
            ViewData["coursedetails"] = GetAllCourses();

            return View(lst);
        }

        //public JsonResult GetTrainingCourse()
        //{
        //    List<TblTrainingCourse> t = courseService.GetAllCourses().ToList();
        //    return Json(t);
        //}

        [HttpPost]
        public TblTrainingCourseTopic AddCourseTopic([FromBody] TblTrainingCourseTopic cp)
        {
            //coursetopicservice.GetAllCourseTopic().Add(cp);
            courseTopicService.AddCourseTopic(cp);

            return cp;
        }

        [HttpPost]
        public TblTrainingCourse AddCourseTopicFee([FromBody] TblTrainingCourse cp)
        {
            //coursetopicservice.GetAllCourseTopic().Add(cp);
            foreach (var cf in cp.TblTrainingCourseFees)
            {
                cf.CourseId = cp.CourseId;
                //cf.FeeModeId = courseService.getFeeMode(cf.FeeMode.FeeModeName);
                cf.FeeMode = null;
            }
            foreach (var cfm in cp.TblTrainingCourseFees)
            {
                courseTopicService.AddCourseTopicFee(cfm);

            }

            return cp;
        }







        [HttpGet]
        public IActionResult CourseSyllabus(int course_id)
        {
            var course = courseService.GetCourseById(course_id);
            if (course == null)
                return NotFound();

            // Fees
            course.TblTrainingCourseFees = courseFeeService.GetAllTrainingCourseFeeByID(course_id);

            // Topics & contents
            var topics = courseTopicService.GetAllCourseTopicbyId(course_id);
            foreach (var tp in topics)
            {
                tp.Topic = topicService.GetTrainingTopicById(tp.TopicId);
                tp.Topic.TblTopicContents = topicService.GetTrainingTopicContentById(tp.TopicId);
            }
            course.TblTrainingCourseTopics = topics;

            return View(course);
        }



        [HttpGet]
        public async Task<IActionResult> DownloadCourseSyllabus(int course_id)
        {
            // build model (same as your code)...
            TblTrainingCourse c = courseService.GetCourseById(course_id);
            c.TblTrainingCourseFees = courseFeeService.GetAllTrainingCourseFeeByID(course_id);
            var topics = courseTopicService.GetAllCourseTopicbyId(course_id);
            foreach (var tp in topics)
            {
                tp.Topic = topicService.GetTrainingTopicById(tp.TopicId);
                tp.Topic.TblTopicContents = topicService.GetTrainingTopicContentById(tp.TopicId);
            }
            c.TblTrainingCourseTopics = topics;

            string htmlContent = await _razorViewToStringRenderer.RenderViewToStringAsync(this, "courseSyllabusPdf", c);

            // baseUri helps resolve relative paths in HTML (css/images)
            var baseUri = $"{Request.Scheme}://{Request.Host}{Request.PathBase}/";
            var converterProperties = new ConverterProperties();
            converterProperties.SetBaseUri(baseUri);

            using (var ms = new MemoryStream())
            {
                // create writer normally, then tell it NOT to close the underlying stream
                var writer = new PdfWriter(ms);          // ok: PdfWriter(Stream)
                writer.SetCloseStream(false);            // IMPORTANT: prevents writer from closing the MemoryStream

                using (var pdf = new PdfDocument(writer))
                {
                    // convert HTML -> PDF into the PdfDocument
                    HtmlConverter.ConvertToPdf(htmlContent, pdf, converterProperties);
                    // pdf.Close() is called by the using
                }

                // get bytes BEFORE leaving using block (ms still alive here)
                var bytes = ms.ToArray();
                //return File(bytes, "application/pdf", "CourseSyllabus.pdf");


                var safeFileName = string.Join("_", c.CourseName.Split(Path.GetInvalidFileNameChars())) + ".pdf";
                return File(bytes, "application/pdf", safeFileName);







            }
        }
    }








    //public IActionResult CourseSyllabus()
    //{
    //    ViewData["courseList"] = new SelectList(courseService.GetAllCourses(), "CourseId", "CourseName");
    //    return View();
    //}


    //[HttpGet]
    //public IActionResult CourseSyllabus(int course_id)
    //{
    //    ViewData["course"] = null;

    //    TblTrainingCourse c = new TblTrainingCourse();
    //    c = courseService.GetCourseById(course_id);
    //    List<TblTrainingCourseFee> fees = new List<TblTrainingCourseFee>();
    //    fees = courseFeeService.GetAllTrainingCourseFeeByID(course_id);
    //    c.TblTrainingCourseFees = fees;
    //    List<TblTrainingCourseTopic> topics = new List<TblTrainingCourseTopic>();
    //    topics = courseTopicService.GetAllCourseTopicbyId(course_id);

    //    List<TblTrainingCourseTopic> topiclist = new List<TblTrainingCourseTopic>();
    //    foreach (TblTrainingCourseTopic tp in topics)
    //    {
    //        tp.Topic = topicService.GetTrainingTopicById(tp.TopicId);
    //        var contentlist = topicService.GetTrainingTopicContentById(tp.TopicId);
    //        //var contentstring = string.Join(", ", contentlist);
    //        //tp.Topic.TopicName =  tp.Topic.TopicName + " :- " + contentstring;
    //        tp.Topic.TblTopicContents = contentlist;

    //        topiclist.Add(tp);



    //    }

    //    c.TblTrainingCourseTopics = topiclist;
    //    ViewData["course"] = c;
    //    ViewBag.course = c;
    //    //ViewBag.courses = new SelectList(courseservice.GetAllTrainingCourse(), "CourseId", "CourseName");

    //    return View();
    //}






    //[HttpPost]
    //public IActionResult DownloadPdf(string htmlContent, int id)
    //{
    //    var course = courseService.GetCourseById(id);
    //    if (course == null) return NotFound();

    //    using (var memoryStream = new MemoryStream())
    //    {
    //        // Convert HTML to PDF
    //        HtmlConverter.ConvertToPdf(htmlContent, memoryStream);

    //        byte[] pdfBytes = memoryStream.ToArray();

    //        return File(pdfBytes, "application/pdf", $"{course.CourseName}_Syllabus.pdf");
    //    }
    //}


    //[HttpPost]
    //public IActionResult DownloadPdf(int id, string htmlContent)
    //{
    //    // Get course (same as in CourseSyllabus)
    //    var course = courseService.GetCourseById(id);
    //    if (course == null)
    //        return NotFound();

    //    course.TblTrainingCourseFees = courseFeeService.GetAllTrainingCourseFeeByID(id);

    //    var topics = courseTopicService.GetAllCourseTopicbyId(id);
    //    foreach (var tp in topics)
    //    {
    //        tp.Topic = topicService.GetTrainingTopicById(tp.TopicId);
    //        tp.Topic.TblTopicContents = topicService.GetTrainingTopicContentById(tp.TopicId);
    //    }
    //    course.TblTrainingCourseTopics = topics;

    //    // Ensure we have some HTML to convert
    //    if (string.IsNullOrEmpty(htmlContent))
    //        return BadRequest("No syllabus content provided.");

    //    using (var ms = new MemoryStream())
    //    {
    //        var writer = new PdfWriter(ms);
    //        var pdf = new PdfDocument(writer);

    //        ConverterProperties props = new ConverterProperties();
    //        HtmlConverter.ConvertToPdf(htmlContent, pdf, props);

    //        pdf.Close();

    //        return File(ms.ToArray(), "application/pdf", $"{course.CourseName}_Syllabus.pdf");
    //    }
    //}





}
