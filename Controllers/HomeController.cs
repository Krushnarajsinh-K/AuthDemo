using AuthDemo.Models;
using AuthDemo.Service.Auth2;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace AuthDemo.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IAuthRepository _repo;

        public HomeController(ILogger<HomeController> logger,IAuthRepository repo)
        {
            _logger = logger;
            _repo = repo;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        //[Authorize(Roles ="Admin")]
        //public IActionResult AdminDashBoard() 
        //{
        //    return View();
        //}

        //[Authorize(Roles = "Student")]
        //public IActionResult StudentDashBoard()
        //{
        //    return View();
        //}

        //[Authorize(Roles = "Teacher")]
        //public IActionResult TeacherDashBoard()
        //{
        //    return View();
        //}

        [Authorize]
        public IActionResult Dashboard()
        {
            if (User.IsInRole("HR"))
                return View("HRDashboard");

            if (User.IsInRole("Manager"))
                return View("ManagerDashboard");

            if (User.IsInRole("Supervisor"))
                return View("SupervisorDashboard");

            if (User.IsInRole("Support"))
                return View("SupportDashboard");

            if (User.IsInRole("Accountant"))
                return View("AccountantDashboard");

            return View("OperatorDashboard");
        }

        [Authorize(Roles = "HR,Manager,Supervisor,Support,Accountant,Operator")]
        public IActionResult Users()
        {
            
            if (User.IsInRole("HR"))
            {
                var users = _repo.GetAllUsers();
                return View(users);
            }

           
            if (User.IsInRole("Manager"))
            {
                var users = _repo.GetAllUsers();
                return View(users);
            }

            var userId = int.Parse(User.FindFirst("UserId").Value);
            var userData = _repo.GetUserById(userId);

            return View(userData);
        }
    }
}
