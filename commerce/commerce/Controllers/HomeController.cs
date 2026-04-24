using System.Diagnostics;
using commerce.Models;
using Microsoft.AspNetCore.Mvc;

namespace commerce.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult HomePage()
        {
            ViewBag.FullName = HttpContext.Session.GetString("FullName");

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult About()
        {
            ViewBag.FullName = HttpContext.Session.GetString("FullName");

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Profile()
        {
            ViewBag.FullName = HttpContext.Session.GetString("FullName");
            var email = HttpContext.Session.GetString("Email");
            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            return View(user);
        }

        [HttpPost]
        public IActionResult ChangePassword([FromBody] PasswordReset request)
        {
            var user = _context.Users.FirstOrDefault(u => u.UserId == request.Id);
            if (user == null || user.Password != request.CurrentPassword)
            {
                return Json(new { success = false, message = "Mevcut şifre yanlış." });
            }
            user.Password = request.NewPassword;
            _context.SaveChanges();
            return Json(new { success = true, message = "Şifre başarıyla değiştirildi." });
        }

        public IActionResult DeleteUser()
        {
            var email = HttpContext.Session.GetString("Email");
            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
                HttpContext.Session.Clear();
                return RedirectToAction("HomePage", "Home");
            }
            return RedirectToAction("Home","Profile");
        }

        [HttpPost]
        public IActionResult UpdateProfile([FromBody] UpdateUser update) { 
            var email = HttpContext.Session.GetString("Email");
            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            if (user != null)
            {
                user.NameAndSurname = update.NameAndSurname;
                user.Birthday = update.Birthday;
                _context.SaveChanges();
                return Json(new { success = true, message = "Profil başarıyla güncellendi." });
            }
            return Json(new { success = false, message = "Profil güncellenemedi." });

        }
    }
}
