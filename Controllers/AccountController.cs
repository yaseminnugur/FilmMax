// Controllers/AccountController.cs
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FilmMax.Models;
using FilmMax.Models.ViewModels;

namespace FilmMax.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                _context.Users.Add(user);
                _context.SaveChanges();
                return RedirectToAction("Login");
            }

            return View(user);
        }
        
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel giris)
        {
            if (!ModelState.IsValid)
                return View(giris);

            var user = _context.Users.FirstOrDefault(u =>
                u.KullaniciAdi == giris.KullaniciAdi &&
                u.Sifre == giris.Sifre);

            if (user != null)
            {
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("KullaniciAdi", user.KullaniciAdi);
                return RedirectToAction("List", "Film");
            }

            ViewBag.Hata = "Kullanıcı adı veya şifre yanlış!";
            return View(giris);
        }



        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
        
        [HttpGet]
        public IActionResult Profile()
        {
            var kullaniciAdi = HttpContext.Session.GetString("KullaniciAdi");

            if (string.IsNullOrEmpty(kullaniciAdi))
                return RedirectToAction("Login");

            var user = _context.Users.FirstOrDefault(u => u.KullaniciAdi == kullaniciAdi);
            if (user == null)
                return RedirectToAction("Login");

            var model = new UserProfileViewModel
            {
                KullaniciAdi = user.KullaniciAdi,
                Email = user.Email
            };

            return View(model);
        }



    }
    
}