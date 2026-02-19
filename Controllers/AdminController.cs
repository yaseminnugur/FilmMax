using FilmMax.Data;
using Microsoft.AspNetCore.Mvc;
using FilmMax.Models;
using System.Linq;

namespace FilmMax.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Panel()
        {
            var filmler = _context.Filmler.ToList();
            return View(filmler);
        }
    }
}