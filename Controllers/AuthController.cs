using AuthDemo.Service.Auth;
using AuthDemo.ViewModels;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static AuthDemo.Domain.DTO;
using System.Security.Claims;

namespace AuthDemo.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthRepository _repo;

        public AuthController(IAuthRepository repo)
        {
            _repo = repo;
        }


        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var dto = new RegisterDTO
            {
                Username = model.Username,
                Email = model.Email,
                Password = model.Password
            };

            var result = await _repo.RegisterAsync(dto);

            if (!result)
            {
                ModelState.AddModelError("", "Registration Failed");
                return View(model);
            }

            // After register → go to login
            return RedirectToAction("Login");
        }

        // ================= LOGIN =================

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var dto = new LoginDTO
            {
                Email = model.Email,
                Password = model.Password
            };

            var user = await _repo.LoginAsync(dto);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid Email or Password");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(claims,CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            // 🍪 Create Cookie
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,principal,
                new AuthenticationProperties
                {
                    IsPersistent = true
                });

            // 🔀 Role-based redirect
            switch (user.Role)
            {
                case "Admin":
                    return RedirectToAction("AdminDashboard", "Home");

                case "Teacher":
                    return RedirectToAction("TeacherDashboard", "Home");

                default:
                    return RedirectToAction("StudentDashboard", "Home");
            }
        }
            
        // ================= LOGOUT =================

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login");
        }

        // ================= ACCESS DENIED =================

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
