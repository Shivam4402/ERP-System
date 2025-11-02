using ERP_Model.Models;
using ERP_Services.Services.Implementation;
using ERP_Services.Services.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP_System.Areas.StudentArea.Controllers
{
    [Area("StudentArea")]
    public class StudentAccountController : Controller
    {

        private readonly ILocationService _locationService;
        private readonly ICenterService _centerService;
        private readonly IStudentService _studentService;
        IWebHostEnvironment _env;

        SignInManager<IdentityUser> signInManager;
        UserManager<IdentityUser> userManager;


        public StudentAccountController(IStudentService service, SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager, ICenterService centerService, ILocationService locationService, IWebHostEnvironment env)
        {
            
            _locationService = locationService;
            _centerService = centerService;
            _studentService = service;
            this.signInManager = signInManager;
            this.userManager = userManager;
            _env = env;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Dashboard()
        {
            return View();
        }

        public async Task<IActionResult> Profile()
        {
            var userId = userManager.GetUserId(User); // Identity user Id (string)

            if(string.IsNullOrWhiteSpace(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var student = await _studentService.GetStudentByIdentityIdAsync(userId);

            if (student == null)
            {
                return NotFound("Student profile not found.");
            }

            return View(student);
        }


        public async Task<IActionResult> Registration()
        {
            ViewData["CenterList"] = await _centerService.GetAllCentersAsync();
            ViewData["LocationList"] = _locationService.GetAllLocation();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Registration(StudentRegistrationViewModel model, IFormFile photo)
        {
            if (photo != null && !string.IsNullOrEmpty(photo.FileName))
            {
                string imgname = model.FirstName + Guid.NewGuid().ToString("N").Substring(0, 10) + Path.GetExtension(photo.FileName);
                string imgpath = _env.WebRootPath + "/ProfileImg/" + imgname;
                FileStream fs = new FileStream(imgpath, FileMode.Create);
                photo.CopyTo(fs);
                fs.Close();
                model.Photo = imgname;

            }
            


            if (ModelState.IsValid)
            {
                var user = new IdentityUser
                {
                    UserName = model.Email,
                    Email = model.Email
                };

                var result = await userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    var student = new TblStudentDetail
                    {
                        StudentCode = model.StudentCode,
                        FirstName = model.FirstName,
                        MiddleName = model.MiddleName,
                        LastName = model.LastName,
                        MobileNumber = model.MobileNumber,
                        AlternativeNumber = model.AlternativeNumber,
                        BirthDate = model.BirthDate,
                        Photo = model.Photo,
                        LocationId = model.LocationId,
                        LocalAddress = model.LocalAddress,
                        PermanentAddress = model.PermanentAddress,
                        CenterId = model.CenterId,
                        Password = model.Password,
                        //Password = "Null",
                        EmailAddress = model.Email,
                        Id = user.Id,
                        Status = "valid"
                    };

                    
                    await _studentService.AddStudentAsync(student);

                    ViewData["CenterList"] = await _centerService.GetAllCentersAsync();
                    ViewData["LocationList"] = _locationService.GetAllLocation();

                    return RedirectToAction("Login","Account"); 


                }


                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

            }

            return View(model);
        }
    }
}
