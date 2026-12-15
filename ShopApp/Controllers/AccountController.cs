using Business.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ShopApp.EmailServices;
using ShopApp.Extentions;
using ShopApp.Identity;
using ShopApp.Models;

namespace ShopApp.Controllers
{
    [AutoValidateAntiforgeryToken] //will be added to post methods
    public class AccountController : Controller
    {
        private readonly UserManager<User> userManager;
        private readonly SignInManager<User> signInManager;
        private readonly IEmailSender emailSender;
        private readonly ICartService cartService;
        public AccountController(UserManager<User> _userManager, SignInManager<User> _signInManager, IEmailSender _emailSender, ICartService _cartService)
        {
            userManager = _userManager;
            signInManager = _signInManager;
            emailSender = _emailSender;
            cartService = _cartService;
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = new User()
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                UserName = model.Username,
                Email = model.Email,
            };
            var result = await userManager.CreateAsync(user, model.Password);
            if(result.Succeeded)
            {
                var code = await userManager.GenerateEmailConfirmationTokenAsync(user);
                var url = Url.Action("ConfirmEmail", "Account", new
                {
                    userId = user.Id,
                    token = code
                });
                await emailSender.SendEmailAsync(model.Email, "Verify your email.", $"To verify your email, click on the <a href='{Request.Scheme}://{Request.Host}{url}'>link.</a>");

                return RedirectToAction("Login", "Account");
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(model);
        }
        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            return View(new LoginModel() { ReturnUrl = returnUrl });
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!@ModelState.IsValid)
            {
                return View(model);
            }
            var user = await userManager.FindByEmailAsync(model.Email);
            if (user == null || !(await userManager.CheckPasswordAsync(user, model.Password)))
            {
                TempData.Put("message", new AlertMessage() { Title = "Invalidation", Message = "Invalid email or password.", AlertType = "danger" });
                return View(model);
            }
            if(!await userManager.IsEmailConfirmedAsync(user))
            {
                TempData.Put("message", new AlertMessage() { Title = "Confirmation", Message = "Please confirm your email.", AlertType = "warning" });
                return View(model);
            }
            //true: sign-in cookie should persist even after the browser is closed. false: whether the user should be locked out on failure.
            var result = await signInManager.PasswordSignInAsync(user, model.Password, true, false);
            if (result.Succeeded)
            {
                return Redirect(model.ReturnUrl ?? "~/");
            }
            return View(model);
        }
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            TempData.Put("message", new AlertMessage() { Title = "Logged out", Message = "You logged out successfully.", AlertType = "warning" });

            return Redirect("~/");
        }
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            if (userId == null || token == null)
            {
                TempData.Put("message", new AlertMessage() { Title = "Invalidation", Message = "Invalid token.", AlertType = "danger" });
                return View();
            }
            var user = await userManager.FindByIdAsync(userId);
            if (user!= null)
            {
                var result = await userManager.ConfirmEmailAsync(user, token);
                if (result.Succeeded)
                {
                    cartService.InitializeCart(user.Id); //when a user confirms his/her email, a cart will be created.
                    TempData.Put("message", new AlertMessage() { Title = "Verification", Message = "Your account is verified.", AlertType = "success" });
                    return View();
                }
            }
            TempData.Put("message", new AlertMessage() { Title = "Verification", Message = "Your account has not been verified.", AlertType = "warning" });
            return View();
        }
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string Email)
        {
            if (string.IsNullOrEmpty(Email))
            {
                return View();
            }
            var user = await userManager.FindByEmailAsync(Email);
            if (user == null)
            {
                return View();
            }
            var code = await userManager.GeneratePasswordResetTokenAsync(user);
            var url = Url.Action("ResetPassword", "Account", new
            {
                userId = user.Id,
                token = code
            });
            await emailSender.SendEmailAsync(Email, "Reset password.", $"To Reset your password, click on the <a href='{Request.Scheme}://{Request.Host}{url}'>link.</a>");
            return View();
        }
        [HttpGet]
        public IActionResult ResetPassword(string userId, string token)
        {
            if(userId == null || token == null)
            {
                return RedirectToAction("Index", "Home");
            }
            var model = new ResetPasswordModel { Token = token };
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordModel model)
        {
            if(!ModelState.IsValid)
            {
                return View(model);
            }
            var user = await userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                return RedirectToAction("Index", "Home");
            }
            var result = await userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if (result.Succeeded)
            {
                return RedirectToAction("Login", "Account");
            }
            return View(model);
        }
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Manage()
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login");
            }
            return View(GetManageModel(user));
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> UpdateProfile([Bind(Prefix = "Profile")] ProfileModel profile)
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login");
            }
            if (ModelState.IsValid)
            {
                user.FirstName = profile.FirstName;
                user.LastName = profile.LastName;
                var result = await userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    TempData.Put("message", new AlertMessage() { Title = "Profile", Message = "Your profile has been updated.", AlertType = "success" });
                    return RedirectToAction("Manage");
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("Profile", error.Description);
                }
            }
            var model = GetManageModel(user);
            model.Profile.FirstName = profile.FirstName;
            model.Profile.LastName = profile.LastName;
            return View("Manage", model);
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> ChangePassword([Bind(Prefix = "Password")] ChangePasswordModel password)
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login");
            }
            if (ModelState.IsValid)
            {
                var result = await userManager.ChangePasswordAsync(user, password.CurrentPassword, password.NewPassword);
                if (result.Succeeded)
                {
                    await signInManager.RefreshSignInAsync(user);
                    TempData.Put("message", new AlertMessage() { Title = "Password", Message = "Your password has been changed.", AlertType = "success" });
                    return RedirectToAction("Manage");
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("Password", error.Description);
                }
            }
            return View("Manage", GetManageModel(user));
        }
        private ManageModel GetManageModel(User user)
        {
            return new ManageModel
            {
                Profile = new ProfileModel
                {
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Username = user.UserName,
                    Email = user.Email
                }
            };
        }
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
