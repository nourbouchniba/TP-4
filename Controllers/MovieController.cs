using MongoDB.Driver;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using TP2.Data;
using TP2.Models;

namespace TP2.Controllers
{
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IMongoCollection<Review> _reviews;
        private readonly IWebHostEnvironment _environment;

        public MovieController(
            ApplicationDbContext db,
            IMongoDatabase mongoDatabase,
            IWebHostEnvironment environment)
        {
            _db = db;
            _reviews = mongoDatabase.GetCollection<Review>("Reviews");
            _environment = environment;
        }

        // INDEX
        public async Task<IActionResult> Index(
            string sortOrder, int page = 1, int pageSize = 5)
        {
            ViewBag.NameSort = sortOrder == "name"
                ? "name_desc" : "name";
            ViewBag.CurrentSort = sortOrder;
            ViewBag.Page = page;

            var movies = _db.Movies
                .Include(m => m.Genre)
                .AsQueryable();

            if (sortOrder == "name")
                movies = movies.OrderBy(m => m.Name);
            else if (sortOrder == "name_desc")
                movies = movies.OrderByDescending(m => m.Name);

            int total = await movies.CountAsync();

            var result = await movies
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPages =
                (int)Math.Ceiling(total / (double)pageSize);

            return View(result);
        }

        // DETAILS
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _db.Movies
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
                return NotFound();

            var reviews = await _reviews
                .Find(r => r.MovieId == id)
                .ToListAsync();

            var viewModel = new MovieDetailsViewModel
            {
                Movie = movie,
                Reviews = reviews,
                AverageRating = reviews.Any()
                    ? reviews.Average(r => r.Rating)
                    : 0
            };

            return View(viewModel);
        }

        // CREATE GET
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            LoadGenres();
            return View();
        }

        // CREATE POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            [Bind("Name,GenreId")] Movie movie,
            IFormFile? imageFile)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                var allowedExtensions = new[]
                {
                    ".jpg", ".jpeg", ".png", ".webp"
                };

                var extension = Path.GetExtension(
                    imageFile.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("",
                        "Format accepté : JPG, JPEG, PNG ou WEBP.");
                }

                if (imageFile.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError("",
                        "L'image ne doit pas dépasser 5 Mo.");
                }
            }

            if (!ModelState.IsValid)
            {
                LoadGenres(movie.GenreId);
                return View(movie);
            }

            if (imageFile != null && imageFile.Length > 0)
            {
                var folder = Path.Combine(
                    _environment.WebRootPath,
                    "images",
                    "movies"
                );

                Directory.CreateDirectory(folder);

                var fileName = Guid.NewGuid().ToString() +
                    Path.GetExtension(imageFile.FileName);

                var filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(
                    filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                movie.ImageUrl = "/images/movies/" + fileName;
            }

            movie.IsAvailable = true;

            _db.Movies.Add(movie);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // CHARGER LES GENRES
        private void LoadGenres(int? selectedGenreId = null)
        {
            ViewBag.GenreId = new SelectList(
                _db.Genres.AsNoTracking().ToList(),
                "Id",
                "Name",
                selectedGenreId
            );
        }

        // EDIT GET
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _db.Movies.FindAsync(id);

            if (movie == null)
                return NotFound();

            LoadGenres(movie.GenreId);

            return View(movie);
        }

        // EDIT POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Name,GenreId")] Movie movie,
            IFormFile? imageFile)
        {
            if (id != movie.Id)
                return NotFound();

            if (imageFile != null && imageFile.Length > 0)
            {
                var allowedExtensions = new[]
                {
                    ".jpg", ".jpeg", ".png", ".webp"
                };

                var extension = Path.GetExtension(
                    imageFile.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("",
                        "Format accepté : JPG, JPEG, PNG ou WEBP.");
                }

                if (imageFile.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError("",
                        "L'image ne doit pas dépasser 5 Mo.");
                }
            }

            if (!ModelState.IsValid)
            {
                LoadGenres(movie.GenreId);
                return View(movie);
            }

            var existingMovie = await _db.Movies.FindAsync(id);

            if (existingMovie == null)
                return NotFound();

            existingMovie.Name = movie.Name;
            existingMovie.GenreId = movie.GenreId;

            if (imageFile != null && imageFile.Length > 0)
            {
                var folder = Path.Combine(
                    _environment.WebRootPath,
                    "images",
                    "movies"
                );

                Directory.CreateDirectory(folder);

                var extension = Path.GetExtension(
                    imageFile.FileName);

                var fileName = Guid.NewGuid().ToString() +
                    extension;

                var filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(
                    filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                existingMovie.ImageUrl =
                    "/images/movies/" + fileName;
            }

            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // DELETE GET
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _db.Movies
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
                return NotFound();

            return View(movie);
        }

        // DELETE POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _db.Movies.FindAsync(id);

            if (movie != null)
            {
                _db.Movies.Remove(movie);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}