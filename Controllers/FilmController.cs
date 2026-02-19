using Microsoft.AspNetCore.Mvc;
using FilmMax.Models;
using System.Linq;

namespace FilmMax.Controllers
{
    public class FilmController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FilmController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult List()
        {
            var filmler = _context.Filmler.ToList();
            return View(filmler);
        }

        // GET: /Film/Ekle
        
        // GET: /Film/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

// POST: /Film/Create
        
        [HttpPost]
        public IActionResult Create(Film film)
        {
            if (!ModelState.IsValid)
            {
                Console.WriteLine("⛔ ModelState geçersiz!");
                foreach (var entry in ModelState)
                {
                    var key = entry.Key;
                    foreach (var error in entry.Value.Errors)
                    {
                        Console.WriteLine($"🔸 Alan: {key} - Hata: {error.ErrorMessage}");
                    }
                }

                return View(film);
            }

            film.OrtalamaPuan = 0;
            film.OySayisi = 0;

            _context.Filmler.Add(film);
            _context.SaveChanges();
            return RedirectToAction("List");
        }
        // GET: /Film/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var film = _context.Filmler.FirstOrDefault(f => f.Id == id);
            if (film == null)
                return NotFound();

            return View(film);
        }

// POST: /Film/Edit
        [HttpPost]
        public IActionResult Edit(Film film)
        {
            if (ModelState.IsValid)
            {
                _context.Filmler.Update(film);
                _context.SaveChanges();
                return RedirectToAction("Panel", "Admin");
            }

            return View(film);
        }
        // GET: /Film/Delete/5
        public IActionResult Delete(int id)
        {
            var film = _context.Filmler.FirstOrDefault(f => f.Id == id);
            if (film == null)
                return NotFound();

            _context.Filmler.Remove(film);
            _context.SaveChanges();
            return RedirectToAction("Panel", "Admin");
        }
        public IActionResult Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return View("SearchResults", new List<Film>());
            }

            var sonuc = _context.Filmler
                .Where(f => f.Baslik.Contains(query))
                .ToList();

            return View("SearchResults", sonuc);
        }








    }
}