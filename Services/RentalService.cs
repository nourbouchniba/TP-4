using Microsoft.EntityFrameworkCore;
using TP2.Data;
using TP2.Models;

namespace TP2.Services
{
   public class RentalService : IRentalService
    {
        private readonly ApplicationDbContext _catalogDb;
        private readonly RentalDbContext _rentalDb;

        public RentalService(
            ApplicationDbContext catalogDb,
            RentalDbContext rentalDb)
        {
            _catalogDb = catalogDb;
            _rentalDb = rentalDb;
        }

        public async Task<bool> RentMovieAsync(int movieId, int customerId)
        {
            var movie = await _catalogDb.Movies
                .FirstOrDefaultAsync(m => m.Id == movieId);

            if (movie == null || !movie.IsAvailable)
                return false;

            var customerExists = await _rentalDb.Customers
                .AnyAsync(c => c.Id == customerId);

            if (!customerExists)
                return false;

            // Réserver le film dans CinemaDb
            movie.IsAvailable = false;

            try
            {
                await _catalogDb.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Le film a été modifié par une autre opération
                return false;
            }

            try
            {
                // Enregistrer la location dans RentalDb
                var rental = new Rental
                {
                    MovieId = movieId,
                    CustomerId = customerId,
                    RentedAt = DateTime.Now
                };

                _rentalDb.Rentals.Add(rental);
                await _rentalDb.SaveChangesAsync();

                return true;
            }
            catch
            {
                // Compensation : remettre le film disponible
                movie.IsAvailable = true;
                await _catalogDb.SaveChangesAsync();

                return false;
            }
        }
        public async Task<List<Rental>> GetLastRentalsAsync(
    int customerId, int n)
{
    return await _rentalDb.Rentals
        .Where(r => r.CustomerId == customerId)
        .OrderByDescending(r => r.RentedAt)
        .Take(n)
        .ToListAsync();
}
    public async Task<List<MostRentedMovieVm>>
    GetMostRentedMoviesAsync(int top)
{
    var rentals = await _rentalDb.Rentals
        .GroupBy(r => r.MovieId)
        .Select(g => new
        {
            MovieId = g.Key,
            Count = g.Count()
        })
        .OrderByDescending(x => x.Count)
        .Take(top)
        .ToListAsync();

    var movieIds = rentals
        .Select(r => r.MovieId)
        .ToList();

    var movies = await _catalogDb.Movies
        .Where(m => movieIds.Contains(m.Id))
        .ToListAsync();

    return rentals.Select(r => new MostRentedMovieVm
    {
        Name = movies.FirstOrDefault(
            m => m.Id == r.MovieId)?.Name ?? "Inconnu",
        Count = r.Count
    }).ToList();
}
        public async Task<List<Movie>> GetNeverRentedMoviesAsync()
{
    var rentedMovieIds = await _rentalDb.Rentals
        .Select(r => r.MovieId)
        .Distinct()
        .ToListAsync();

    return await _catalogDb.Movies
        .Where(m => !rentedMovieIds.Contains(m.Id))
        .ToListAsync();
}
public async Task<double> GetAverageRentalsPerCustomerAsync()
{
    int totalCustomers = await _rentalDb.Customers.CountAsync();
    int totalRentals = await _rentalDb.Rentals.CountAsync();

    if (totalCustomers == 0)
        return 0;

    return (double)totalRentals / totalCustomers;
}
    public async Task<List<RentalHistoryVm>> GetRentalHistoryAsync(
    int customerId)
{
    // 1. Récupérer les locations du client
    var rentals = await _rentalDb.Rentals
        .Where(r => r.CustomerId == customerId)
        .OrderByDescending(r => r.RentedAt)
        .ToListAsync();

    // 2. Récupérer les identifiants des films
    var movieIds = rentals
        .Select(r => r.MovieId)
        .Distinct()
        .ToList();

    // 3. Récupérer tous les films concernés
    var movies = await _catalogDb.Movies
        .Where(m => movieIds.Contains(m.Id))
        .ToDictionaryAsync(m => m.Id, m => m.Name);

    // 4. Construire l'historique
    return rentals.Select(r => new RentalHistoryVm
    {
        MovieName = movies.ContainsKey(r.MovieId)
            ? movies[r.MovieId]
            : "Inconnu",
        RentedAt = r.RentedAt
    }).ToList();
}
    }
}