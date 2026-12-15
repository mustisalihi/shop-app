using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ShopApp.Identity;
using ShopApp.Models;

namespace ShopApp.Controllers
{
    [Authorize(Roles = "admin")]
    public class UserController : Controller
    {
        private readonly UserManager<User> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        public UserController(UserManager<User> _userManager, RoleManager<IdentityRole> _roleManager)
        {
            userManager = _userManager;
            roleManager = _roleManager;

        }
        public IActionResult UserList()
        {
            return View(userManager.Users);
        }
        [HttpGet]
        public async Task<IActionResult> UserEdit(string id)
        {
            var user = await userManager.FindByIdAsync(id);
            if (user != null)
            {
                var selectedRoles = await userManager.GetRolesAsync(user);
                var roles = roleManager.Roles.Select(i => i.Name);

                ViewBag.Roles = roles;
                return View(new UserDetailModel()
                {
                    UserId = user.Id, Firstname = user.FirstName, Lastname = user.LastName,
                    Username = user.UserName, Email = user.Email, EmailConfirmed = user.EmailConfirmed,
                    SelectedRoles = selectedRoles
                });
            }
            return Redirect("~/user/List");
        }
        [HttpPost]
        public async Task<IActionResult> UserEdit(UserDetailModel model, string[] selectedRoles)
        {
            if(ModelState.IsValid)
            {
                var user = await userManager.FindByIdAsync(model.UserId);
                if (user != null)
                {
                    user.FirstName = model.Firstname;
                    user.LastName = model.Lastname;
                    user.UserName = model.Username;
                    user.Email = model.Email;
                    user.EmailConfirmed = model.EmailConfirmed;
                    var result = await userManager.UpdateAsync(user);
                    if(result.Succeeded)
                    {
                        var userRoles = await userManager.GetRolesAsync(user);
                        selectedRoles ??= Array.Empty<string>();
                        await userManager.AddToRolesAsync(user,selectedRoles.Except(userRoles).ToArray<string>());
                        await userManager.RemoveFromRolesAsync(user, userRoles.Except(selectedRoles).ToArray<string>());

                        return Redirect("~/user/list");
                    }
                }
                return View(model);
            }
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> UserDelete(User model)
        {
            var user = await userManager.FindByIdAsync(model.Id);
            if (user != null)
            {
                var result = await userManager.DeleteAsync(user);
                if (result.Succeeded)
                {
                    return Redirect("~/user/list");
                }
            }
            return View("UserList", userManager.Users);
        }
        [HttpGet]
        public IActionResult UserCreate()
        {
            var roles = roleManager.Roles.Select(i => i.Name);
            ViewBag.Roles = roles;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UserCreate(UserDetailModel model, string[] selectedRoles)
        {
            if (ModelState.IsValid)
            {
                var user = new User
                {
                    UserName = model.Username,
                    Email = model.Email,
                    FirstName = model.Firstname,
                    LastName = model.Lastname,
                    EmailConfirmed = model.EmailConfirmed
                };
                var result = await userManager.CreateAsync(user);
                if (result.Succeeded)
                {
                    selectedRoles ??= Array.Empty<string>();
                    await userManager.AddToRolesAsync(user, selectedRoles);

                    return Redirect("~/user/list");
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
