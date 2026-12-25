using MongoDB.Driver;
using TP2.Models;

namespace TP2.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly IMongoCollection<Review> _reviews;

        public ReviewRepository(IMongoDatabase mongoDatabase)
        {
            _reviews = mongoDatabase.GetCollection<Review>("Reviews");
        }

        public async Task<List<Review>> GetByMovieIdAsync(int movieId)
        {
            return await _reviews
                .Find(r => r.MovieId == movieId)
                .ToListAsync();
        }
    }
}