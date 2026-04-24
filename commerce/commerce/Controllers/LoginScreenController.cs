using commerce.Models;
using Microsoft.AspNetCore.Mvc;

namespace commerce.Controllers
{
    public class LoginScreenController : Controller
    {
        private readonly AppDbContext _context;

        public LoginScreenController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult HomePage()
        {
            return View();
        }

        [HttpGet]
        public IActionResult LoginPage()
        {
            return View();
        }

        [HttpPost]
        public IActionResult LoginPage(Users model)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == model.Email && u.Password ==model.Password);

            
            if (user == null)
            {
                ViewBag.Error = "Kullanıcı bulunamadı, Veya şifre yanlış Lütfen Tekrar deneyiniz lütfen kayıt olunuz.";
                return View();
            }

            if (user.Authority == 0)
            {
                HttpContext.Session.SetString("FullName", user.NameAndSurname);
                HttpContext.Session.SetString("Email", user.Email);
                HttpContext.Session.SetString("Authority", user.Authority.ToString());
                HttpContext.Session.SetString("Birthday", user.Birthday.ToString("o"));
                return RedirectToAction("HomePage", "Home");
            }
            HttpContext.Session.SetString("FullName", user.NameAndSurname);
            HttpContext.Session.SetString("Email", user.Email);
            HttpContext.Session.SetString("Authority", user.Authority.ToString());
            HttpContext.Session.SetString("Birthday", user.Birthday.ToString("o"));
            return RedirectToAction("HomePage", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
             return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {

            bool passwordMatch = model.Password == model.ConfirmPassword;

            if (!passwordMatch)
            {
                ViewBag.Error = "Şifreler eşleşmiyor";
                return View("Register");
            }
            bool exist = _context.Users.Any
                (x => x.Email == model.Email);

            if(exist)
            {
                ViewBag.Error = "Kullanıcı zaten bulunmakta";
                return View("Register");
            }

            Users user = new Users()
            {
                NameAndSurname = model.NameAndSurname,
                Email = model.Email,
                Birthday = model.Birthday,
                Password = model.Password

            };
            _context.Users.Add(user);
            _context.SaveChanges();

           ViewBag.Success = "Kullanıcı Başarıyla eklendi.";
           return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("HomePage", "Home");
        }

        
    }
}   
