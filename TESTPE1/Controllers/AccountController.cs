using GroupProjectBusiness.Models;
using GroupProjectServices.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Web.ViewModels;

namespace TESTPE1.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;
        private readonly PasswordHasher<User> _passwordHasher;

        public AccountController(IUserService userService)
        {
            _userService = userService;
            _passwordHasher = new PasswordHasher<User>();

        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Forbidden()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (string.IsNullOrEmpty(model.Email) || string.IsNullOrEmpty(model.Password))
            {
                ModelState.AddModelError("", "Email and password are required.");
                TempData["error"] = "Email and password are required.";
                return View();
            }

            var user = await _userService.GetByEmailAsync(model.Email);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid login attempt.");
                TempData["error"] = "Invalid login attempt..";
                return View();
            }

            //// Verify password
            //var result = _passwordHasher.VerifyHashedPassword(user, user.Password, model.Password);
            //if (result == PasswordVerificationResult.Failed)
            //{
            //    ModelState.AddModelError("", "Invalid login attempt.");
            //    TempData["error"] = "Invalid login attempt..";
            //    return View();
            //}
            // ✅ So sánh trực tiếp plain text
            if (user.Password != model.Password)
            {
                ModelState.AddModelError("", "Invalid login attempt.");
                TempData["error"] = "Invalid login attempt.";
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity));

            TempData["success"] = "Login successfully";
            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new User
            {
                Email = model.Email,
                CreatedAt = DateTime.UtcNow,
                Role = model.Role,
                FullName = model.Email
            };

            //user.Password = _passwordHasher.HashPassword(user, model.Password);
            // ✅ Thay bằng:
            user.Password = model.Password;

            await _userService.AddAsync(user);
            TempData["success"] = "Register successfully";
            return RedirectToAction("Login");
        }


        // POST: /Account/LogOut
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogOut()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}
