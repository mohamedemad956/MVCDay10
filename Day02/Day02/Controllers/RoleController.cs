using Day02.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Day02.Controllers
{
    
    public class RoleController : Controller
        {


            private readonly RoleManager<IdentityRole> _roleManager;
            private readonly UserManager<Models.ApplicationUser> _userManager;

            public RoleController(RoleManager<IdentityRole> roleManager, UserManager<Models.ApplicationUser> userManager)
            {
                _roleManager = roleManager;
                _userManager = userManager;
            }

            // 🟢 Add Role
            [HttpGet]
            public IActionResult AddRole() => View();

            [HttpPost]
            public async Task<IActionResult> AddRole(RoleViewModel model)
            {
                if (ModelState.IsValid)
                {
                    var role = new IdentityRole(model.RoleName);
                    var result = await _roleManager.CreateAsync(role);
                    if (result.Succeeded)
                        ViewBag.Message = "Role created successfully ✅";
                    else
                        ModelState.AddModelError("", "Failed to create role");
                }
                return View(model);
            }

            // 🟢 Assign Role to User
            [HttpGet]
            public IActionResult AssignRole() => View();

            [HttpPost]
            public async Task<IActionResult> AssignRole(AssignRoleViewModel model)
            {
                var user = await _userManager.FindByNameAsync(model.UserName);
                if (user == null)
                {
                    ModelState.AddModelError("", "User not found");
                    return View(model);
                }

                var result = await _userManager.AddToRoleAsync(user, model.RoleName);
                if (result.Succeeded)
                    ViewBag.Message = "Role assigned successfully ✅";
                else
                    ModelState.AddModelError("", "Failed to assign role");

                return View(model);
            }
        }
    
}
