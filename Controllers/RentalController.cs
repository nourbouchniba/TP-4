using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using TP2.Models;
using TP2.Services;

namespace TP2.Controllers
{
    [Authorize]
    public class RentalController : Controller
    {
        private readonly RentalService _rentalService;
        private readonly UserManager<ApplicationUser> _userManager;

        public RentalController(
            RentalService rentalService,
            UserManager<ApplicationUser> userManager)
        {
            _rentalService = rentalService;
            _userManager = userManager;
        }

        // GET : formulaire de location
        [HttpGet]
        public async Task<IActionResult> Rent(int movieId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user?.CustomerId == null)
                return Forbid();

            if (movieId <= 0)
                return RedirectToAction("Index", "Movie");

            ViewBag.MovieId = movieId;

            return View();
        }

        // POST : confirmer la location
        [HttpPost]
        [ActionName("Rent")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RentConfirmed(int movieId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user?.CustomerId == null)
                return Forbid();

            if (movieId <= 0)
                return RedirectToAction("Index", "Movie");

            bool success = await _rentalService.RentMovieAsync(
                movieId, user.CustomerId.Value);

            if (!success)
            {
                TempData["Message"] = "Location impossible.";

                return RedirectToAction(
                    "Details", "Movie", new { id = movieId });
            }

            TempData["Message"] = "Location effectuée avec succès !";

            return RedirectToAction(nameof(MesLocations));
        }

        // Historique du client connecté
        [HttpGet]
        public async Task<IActionResult> MesLocations()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user?.CustomerId == null)
                return Forbid();

            var history = await _rentalService
                .GetRentalHistoryAsync(user.CustomerId.Value);

            return View(history);
        }
    }
}