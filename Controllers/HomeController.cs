using Microsoft.AspNetCore.Mvc;
using Session.Models;
using System.Diagnostics;
using System.Runtime.Intrinsics.Arm;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace Session.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly LoginDbContext _loginDbContext;
        public HomeController(ILogger<HomeController> logger, LoginDbContext loginDbContext)
        {
            _logger = logger;
           _loginDbContext = loginDbContext;
        }

        public IActionResult Index()
        {
            //var logins = new Login();
            //logins.Name = "Noman";
            //logins.Email = "noman@gmail.com";
            //logins.Password = "123456";
            //_loginDbContext.Login.Add(logins);
            //_loginDbContext.SaveChanges();
            //HttpContext.Session.SetString("key", "Noman Haider");
            if (HttpContext.Session.GetString("name") == null && HttpContext.Session.GetString("email") == null)
            {
                return RedirectToAction("Login");
            }
            return View();
        }
        public IActionResult About()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("name") != null && HttpContext.Session.GetString("email") != null)
            {
                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpPost]
        public IActionResult Login(Login login)
        {
            if (!ModelState.IsValid)
            {
                var errors = "<ul>" + string.Join("",
                    ModelState.Values.SelectMany(e => e.Errors)
                    .Select(m => $"<li class = 'list-unstyled'>{m.ErrorMessage}</li>")) + "</ul>";
                ViewData["errors"] = errors;
                return View(login);
            }
            var authuser = _loginDbContext.Login.Where(e => e.Email == login.Email && e.Password == login.Password).FirstOrDefault();
            if(authuser != null)
            {
                HttpContext.Session.SetString("name", authuser.Name);
                HttpContext.Session.SetString("email", authuser.Email);
                TempData["message"] = "Login Successfully!";
                return RedirectToAction("Index");
            }
            else
            {
                ViewData["errors"] = "These Provided Credentials Do Not Match to Our Records";
                return View(login);
            }
        }
        public IActionResult Logout()
        {
            if (HttpContext.Session.GetString("name") != null && HttpContext.Session.GetString("email") != null)
            {
                HttpContext.Session.Remove("name");
                HttpContext.Session.Remove("email");
                TempData["message"] = "Logout Successfully!";
                return RedirectToAction("Login");
            }
            else if (HttpContext.Session.GetString("name") == null && HttpContext.Session.GetString("email") == null)
            {
                return RedirectToAction("Login");
            }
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
    }
}
