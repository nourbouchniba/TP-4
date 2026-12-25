using Microsoft.EntityFrameworkCore;
using TP2.Data;
using TP2.Models;

namespace TP2.Repositories
{
    public class MovieRepository
        : GenericRepository<Movie, ApplicationDbContext>,
          IMovieRepository
    {
        private readonly ApplicationDbContext _db;

        public MovieRepository(ApplicationDbContext db)
            : base(db)
        {
            _db = db;
        }

        public async Task<List<Movie>> GetByGenreAsync(int genreId)
        {
            return await _db.Movies
                .Include(m => m.Genre)
                .Where(m => m.GenreId == genreId)
                .ToListAsync();
        }

        public async Task<List<Movie>> GetAvailableAsync()
        {
            return await _db.Movies
                .Include(m => m.Genre)
                .Where(m => m.IsAvailable)
                .ToListAsync();
        }
    }
}