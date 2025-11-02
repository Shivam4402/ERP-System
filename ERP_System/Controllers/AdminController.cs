using ERP_Model.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP_System.Controllers
{


    public class AdminController : Controller
    {
        RoleManager<IdentityRole> roleManager;
        UserManager<IdentityUser> userManager;


        public AdminController(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager)
        {
            this.roleManager = roleManager;
            this.userManager = userManager;
        }



        public async Task<IActionResult> Index()
        {
            List<IdentityRole> roles = await roleManager.Roles.ToListAsync();
            ViewData["ListOfRoles"] = roles;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(RoleModel rm)
        {

            if (ModelState.IsValid)
            {
                bool roleExist = await roleManager.RoleExistsAsync(rm?.RoleName);

                if (roleExist)
                {
                    ModelState.AddModelError(string.Empty, "Role Already Exists");
                }
                else
                {

                    var role = new IdentityRole()
                    {
                        Name = rm.RoleName

                    };


                    var result = await roleManager.CreateAsync(role);

                    if (result.Succeeded)
                    {

                        ViewBag.msg = "Role Added Successfully..!!";

                        ModelState.Clear();

                    }
                    else
                    {
                        foreach (var error in result.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }

                    }

                }

            }

            ViewData["ListOfRoles"] = await roleManager.Roles.ToListAsync();
            return View();


        }



        //// GET: EditRole
        //public async Task<IActionResult> EditRole(string roleId)
        //{
        //    var role = await roleManager.FindByIdAsync(roleId);
        //    if (role == null)
        //    {
        //        ViewBag.ErrorMessage = $"Role with Id = {roleId} cannot be found";
        //        return View("NotFound");
        //    }

        //    var model = new EditRoleViewModel
        //    {
        //        Id = role.Id,
        //        RoleName = role.Name
        //    };


        //    foreach (var user in userManager.Users.ToList())
        //    {
        //        if (await userManager.IsInRoleAsync(user, role.Name))
        //        {
        //            model.Users.Add(user.UserName);
        //        }
        //    }

        //    return View(model);
        //}

        //// POST: EditRole
        //[HttpPost]
        //public async Task<IActionResult> EditRole(EditRoleViewModel model)
        //{
        //    var role = await roleManager.FindByIdAsync(model.Id);
        //    if (role == null)
        //    {
        //        ViewBag.ErrorMessage = $"Role with Id = {model.Id} cannot be found";
        //        return View("NotFound");
        //    }

        //    role.Name = model.RoleName;

        //    var result = await roleManager.UpdateAsync(role);

        //    if (result.Succeeded)
        //    {
        //        return RedirectToAction("EditRole", new { roleId = model.Id });
        //    }

        //    foreach (var user in userManager.Users.ToList())
        //    {
        //        if (await userManager.IsInRoleAsync(user, role.Name))
        //        {
        //            model.Users.Add(user.UserName);
        //        }
        //    }

        //    foreach (var error in result.Errors)
        //    {
        //        ModelState.AddModelError("", error.Description);
        //    }

        //    return View(model);
        //}



        public async Task<IActionResult> EditRole(string roleId)
        {
            IdentityRole role = await roleManager.FindByIdAsync(roleId);

            var model = new EditRoleViewModel()
            {
                Id = role.Id,
                RoleName = role.Name,
                Users = new List<string>()
            };

            //Used to display all users in that roles
            foreach (var user in userManager.Users.ToList())
            {
                if (await userManager.IsInRoleAsync(user, role.Name))
                {
                    model.Users.Add(user.UserName);
                }
            }

            return View(model);

        }







        public async Task<IActionResult> EditUsersInRole(string roleId)
        {
            ViewBag.roleId = roleId;
            var role = await roleManager.FindByIdAsync(roleId);
            ViewBag.roleName = role.Name;

            var model = new List<UserRoleViewModel>();
            foreach (var user in userManager.Users.ToList())
            {
                var umodel = new UserRoleViewModel()
                {
                    UserId = user.Id,
                    UserName = user.UserName
                };

                if (await userManager.IsInRoleAsync(user, role.Name))
                {
                    umodel.isSelected = true;
                }
                else
                {
                    umodel.isSelected = false;
                }

                model.Add(umodel);
            }

            return View(model);

        }


        [HttpPost]
        public async Task<IActionResult> EditUsersInRole(List<UserRoleViewModel> userModels, string roleId)
        {
            var role = await roleManager.FindByIdAsync(roleId);
            if (role == null)
            {
                return NotFound();
            }

            for (int i = 0; i < userModels.Count; i++)
            {
                var user = await userManager.FindByIdAsync(userModels[i].UserId);
                if (user == null) continue;

                var isInRole = await userManager.IsInRoleAsync(user, role.Name);
                IdentityResult result = IdentityResult.Success;

                if (userModels[i].isSelected && !isInRole)
                {
                    result = await userManager.AddToRoleAsync(user, role.Name);
                }
                else if (!userModels[i].isSelected && isInRole)
                {
                    result = await userManager.RemoveFromRoleAsync(user, role.Name);
                }

                if (!result.Succeeded)
                {
                    ModelState.AddModelError(string.Empty, $"Failed to update role for {user.UserName}");
                }
            }

            if (!ModelState.IsValid)
            {
                // Repopulate role info for failed update
                ViewBag.roleId = roleId;
                ViewBag.roleName = role.Name;
                return View(userModels);
            }

            return RedirectToAction("EditRole", new { roleId });
        }







    }



}
