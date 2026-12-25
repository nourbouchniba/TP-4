using TP2.Models;

namespace TP2.Repositories
{
    public interface IReviewRepository
    {
        Task<List<Review>> GetByMovieIdAsync(int movieId);
    }
}