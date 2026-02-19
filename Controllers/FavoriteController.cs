using Microsoft.AspNetCore.Mvc;
using FilmMax.Models;
using System.Linq;

namespace FilmMax.Controllers
{
    public class FavoriteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FavoriteController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Favorite/Index
        public IActionResult Index()
        {
            var favoriler = _context.Favoriler
                .Select(f => f.Film)
                .ToList();

            return View(favoriler);
        }

        // POST: /Favorite/Add/{filmId}
        [HttpPost]
        public IActionResult Add(int filmId)
        {
            // Zaten favorideyse tekrar ekleme
            if (_context.Favoriler.Any(f => f.FilmId == filmId))
                return RedirectToAction("List", "Film");

            var favori = new Favorite { FilmId = filmId };
            _context.Favoriler.Add(favori);
            _context.SaveChanges();

            return RedirectToAction("List", "Film");
        }

        // POST: /Favorite/Remove/{filmId}
        [HttpPost]
        public IActionResult Remove(int filmId)
        {
            var favori = _context.Favoriler.FirstOrDefault(f => f.FilmId == filmId);
            if (favori != null)
            {
                _context.Favoriler.Remove(favori);
                _context.SaveChanges();
            }

            return RedirectToAction("List", "Film");
        }
        
    }
}