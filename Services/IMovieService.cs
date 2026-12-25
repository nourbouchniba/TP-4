using TP2.Models;

namespace TP2.Services
{
    public interface IMovieService
    {
        Task<List<Movie>> GetByGenreAsync(int genreId);

        Task<List<Movie>> GetAllSortedAsync();

        Task<List<Movie>> GetMoviesByGenreIdAsync(int genreId);

        Task<List<Movie>> GetAvailableByGenreAsync(
            int genreId, int page, int pageSize);
        Task<List<MovieListItemVm>> GetMovieListAsync();
        Task<List<MovieCountByGenreVm>> GetMovieCountByGenreAsync();
        Task<List<Movie>> SearchAsync(
    string? keyword,
    int? genreId,
    bool onlyAvailable);
    Task<bool> CanDeleteGenreAsync(int genreId);
    Task CompareExecutionAsync();
    }
}