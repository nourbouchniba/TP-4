using TP2.Models;
using TP2.Data;

namespace TP2.Repositories
{
    public interface IMovieRepository
        : IGenericRepository<Movie, ApplicationDbContext>
    {
        Task<List<Movie>> GetByGenreAsync(int genreId);

        Task<List<Movie>> GetAvailableAsync();
    }
}