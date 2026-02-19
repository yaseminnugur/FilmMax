using Microsoft.AspNetCore.Mvc;
using FilmMax.Models;
using System.Linq;

namespace FilmMax.Controllers
{
    public class PuanlaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PuanlaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Puanla/Index
        public IActionResult Index()
        {
            var filmler = _context.Filmler.ToList();
            return View(filmler);
        }

        // POST: /Puanla/Vote
        [HttpPost]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Vote(int filmId, int puan)
        {
            if (puan < 1 || puan > 5)
                return RedirectToAction("List", "Film");

            var oy = new Vote
            {
                FilmId = filmId,
                Puan = puan
            };
            _context.Puanlar.Add(oy);

            var film = _context.Filmler.FirstOrDefault(f => f.Id == filmId);
            if (film != null)
            {
                film.OySayisi += 1;
                film.OrtalamaPuan = ((film.OrtalamaPuan * (film.OySayisi - 1)) + puan) / film.OySayisi;
            }

            _context.SaveChanges();

            return RedirectToAction("List", "Film");
        }

    }
}