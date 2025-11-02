using ERP_Model.Models;
using ERP_Services.Services.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERP_System.Areas.EmployeeArea.Controllers
{
    [Area("EmployeeArea")]

    public class EmployeeController : Controller
    {
        IEmployeeService _employeeService;
        ILocationService _locationService;
        ICenterService _centerService;
        IDesignationService _designationService;
        IWebHostEnvironment _env;
        SignInManager<IdentityUser> signinmanager;
        UserManager<IdentityUser> usermanager;

        public EmployeeController(IEmployeeService employeeService, ILocationService locationService, ICenterService centerService, IDesignationService designationService, IWebHostEnvironment env, SignInManager<IdentityUser> signinmanager, UserManager<IdentityUser> usermanager)
        {
            _employeeService = employeeService;
            _locationService = locationService;
            _centerService = centerService;
            _designationService = designationService;
            _env = env;
            this.signinmanager = signinmanager;
            this.usermanager = usermanager;

        }

        public ActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Registration()
        {
            ViewBag.Designation = new SelectList(_designationService.GetAllDesignations(), "DesignationId", "DesignationName");
            ViewBag.Location = new SelectList(_locationService.GetAllLocation(), "LocationId", "LocationName");
            ViewBag.Center = new SelectList(await _centerService.GetAllCentersAsync(), "CenterId", "CenterName");

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registration(EmployeeRegistrationViewModel model, IFormFile photo)
        {

            //string imgname = e.FirstName + Path.GetExtension(photo.FileName);
            //string imgpath = _env.WebRootPath + "/profiles/" + imgname;
            //FileStream fs = new FileStream(imgpath, FileMode.Create);
            //photo.CopyTo(fs);
            //fs.Close();
            //e.Photo = imgname;

            if (photo != null && !string.IsNullOrEmpty(photo.FileName))
            {
                string imgname = model.FirstName + Guid.NewGuid().ToString("N").Substring(0, 10) + Path.GetExtension(photo.FileName);
                string imgpath = _env.WebRootPath + "/EmployeeProfile/" + imgname;
                FileStream fs = new FileStream(imgpath, FileMode.Create);
                photo.CopyTo(fs);
                fs.Close();
                model.Photo = imgname;

            }



        


            if (ModelState.IsValid)
            {
                var user = new IdentityUser()
                {
                    UserName = model.Email,
                    Email = model.Email

                };
                
                var result = await usermanager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    var employee = new TblEmployeeDetail
                    {
                        EmployeeCode = model.EmployeeCode,
                        FirstName = model.FirstName,
                        MiddleName = model.MiddleName,
                        LastName = model.LastName,
                        EmailAddress = model.Email,
                        MobileNumber =  model.MobileNumber,
                        JoiningDate = model.JoiningDate,
                        Photo = model.Photo,
                        BirthDate = model.BirthDate,
                        Password = model.Password,
                        LocationId = model.LocationId,
                        LocalAddress = model.LocalAddress,
                        PermanentAddress = model.PermanentAddress,
                        CenterId = model.CenterId,
                        DesignationId = model.DesignationId,
                        Id = user.Id
                    };

                    await _employeeService.AddEmployeeAsync(employee);

                    await signinmanager.SignInAsync(user, isPersistent: false);

                    ViewBag.Designation = new SelectList(_designationService.GetAllDesignations(), "DesignationId", "DesignationName");
                    ViewBag.Location = new SelectList(_locationService.GetAllLocation(), "LocationId", "LocationName");
                    ViewBag.Center = new SelectList(await _centerService.GetAllCentersAsync(), "CenterId", "CenterName");

                    //return RedirectToAction("Login", "Account");
                    return Redirect("~/Account/Login");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);

                }



            }

            return View(model);
        }

    }
}



