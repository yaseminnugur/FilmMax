using Microsoft.AspNetCore.Mvc;

namespace FilmSite.Controllers
{
    public class HomeController : Controller
    {
        // Anasayfa: /Home/Index veya /
        public IActionResult Index()
        {
            return View(); // Views/Home/Index.cshtml'i açar
        }
        public IActionResult Hakkimizda()
        {
            return View();
        }

    }
    
    
}