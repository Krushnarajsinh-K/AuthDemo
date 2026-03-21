using AuthDemo.Domain.Models;
using AuthDemo.Service.Auth2;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AuthDemo.ViewModels;
using Microsoft.AspNetCore.Authorization;
using iTextSharp.text.pdf;
using iTextSharp.text;
using static AuthDemo.Domain.DTO;
using AuthDemo.Service.Utilities;

namespace AuthDemo.Controllers
{
    public class Auth2Controller : Controller
    {
        private readonly IAuthRepository _repo;
        private readonly JwtTokenService _jwtService;

        public Auth2Controller(IAuthRepository repo, JwtTokenService jwtService)
        {
            _repo = repo;
            _jwtService = jwtService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        //cookie
        //[HttpPost]
        //public async Task<IActionResult> Login(LoginViewModel model)
        //{
        //    if (!ModelState.IsValid)
        //        return View(model);


        //    var user = _repo.GetUserByEmail(model.Email,model.Password); 

        //    if (user == null)
        //    {
        //        ModelState.AddModelError("", "Invalid Email or Password");
        //        return View(model);
        //    }


        //    var roles = user.Roles;


        //    var claims = new List<Claim>
        //    {
        //        new Claim(ClaimTypes.Name, user.Username),
        //        new Claim("UserId", user.UserId.ToString())
        //    };


        //    foreach (var role in roles)
        //    {
        //        claims.Add(new Claim(ClaimTypes.Role, role));
        //    }


        //    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);


        //    await HttpContext.SignInAsync(
        //        CookieAuthenticationDefaults.AuthenticationScheme,
        //        new ClaimsPrincipal(identity)
        //    );

        //    return RedirectToAction("Dashboard", "Home");
        //}


        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            var user = _repo.GetUserByEmail(model.Email, model.Password);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid credentials");
                return View(model);
            }

            
            var token = _jwtService.GenerateToken(user);

            
            Response.Cookies.Append("JwtToken", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = false, 
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.Now.AddMonths(1)
            });

            return RedirectToAction("Dashboard", "Home");
        }


        [HttpPost]
        //[Authorize]
        public async Task<IActionResult> Logout()
        {
            //await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            //return RedirectToAction("Login");
            Response.Cookies.Delete("JwtToken");
            return RedirectToAction("Login");
        }

        //pdf
        public IActionResult DownloadUsersPdf()
        {
            List<UserDTO> users;


            var userId = int.Parse(User.FindFirst("UserId").Value);


            if (User.IsInRole("HR") || User.IsInRole("Manager"))
            {
                users = _repo.GetAllUsers();
            }
            else
            {
                users = _repo.GetUserById(userId);
            }


            MemoryStream stream = new MemoryStream();
            Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 10f, 10f);
            PdfWriter.GetInstance(pdfDoc, stream);
            pdfDoc.Open();

            pdfDoc.Add(new Paragraph("User List"));
            pdfDoc.Add(new Paragraph(" "));

            PdfPTable table = new PdfPTable(3);

            table.AddCell("UserId");
            table.AddCell("Username");
            table.AddCell("Email");

            foreach (var user in users)
            {
                table.AddCell(user.UserId.ToString());
                table.AddCell(user.Username);
                table.AddCell(user.Email);
            }

            pdfDoc.Add(table);
            pdfDoc.Close();

            byte[] bytes = stream.ToArray();
            stream.Close();

            return File(bytes, "application/pdf", "Users.pdf");
        }
    }
}
