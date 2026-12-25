using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using TP2.Data;
using TP2.Models;

namespace TP2.Controllers
{
    public class GenreController : Controller
    {
        private readonly ApplicationDbContext _db;

        public GenreController(ApplicationDbContext db)
        {
            _db = db;
        }

        // INDEX : accessible à tous
        public async Task<IActionResult> Index()
        {
            var genres = await _db.Genres
                .AsNoTracking()
                .ToListAsync();

            return View(genres);
        }

        // CREATE GET : Admin uniquement
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // CREATE POST : Admin uniquement
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            [Bind("Name")] Genre genre)
        {
            if (!ModelState.IsValid)
                return View(genre);

            _db.Genres.Add(genre);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}