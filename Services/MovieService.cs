using Microsoft.EntityFrameworkCore;
using TP2.Models;
using TP2.Repositories;
using TP2.Data;

namespace TP2.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;
        private readonly IGenericRepository<Genre, ApplicationDbContext>
    _genreRepository;
        public MovieService(
    IMovieRepository movieRepository,
    IGenericRepository<Genre, ApplicationDbContext> genreRepository)
{
    _movieRepository = movieRepository;
    _genreRepository = genreRepository;
}

        // 1. Films d'un genre choisi
        public async Task<List<Movie>> GetByGenreAsync(int genreId)
        {
            return await _movieRepository.GetByGenreAsync(genreId);
        }

        // 2. Tous les films triés par nom puis par genre
        public async Task<List<Movie>> GetAllSortedAsync()
        {
            return await _movieRepository.Query()
                .Include(m => m.Genre)
                .OrderBy(m => m.Name)
                .ThenBy(m => m.Genre!.Name)
                .ToListAsync();
        }

        // 3. Récupérer les films par GenreId
        public async Task<List<Movie>> GetMoviesByGenreIdAsync(
            int genreId)
        {
            return await _movieRepository.FindAsync(
                m => m.GenreId == genreId);
        }

        // 4. Films disponibles d'un genre avec tri et pagination
        public async Task<List<Movie>> GetAvailableByGenreAsync(
            int genreId, int page, int pageSize)
        {
            page = Math.Max(1, page);
            pageSize = Math.Max(1, pageSize);

            var query = _movieRepository.Query()
                .Include(m => m.Genre)
                .Where(m => m.GenreId == genreId
                         && m.IsAvailable)
                .OrderBy(m => m.Name)
                .ThenBy(m => m.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize);

            // SQL généré par Entity Framework
            Console.WriteLine(query.ToQueryString());

            return await query.ToListAsync();
        }
        public async Task<List<MovieListItemVm>> GetMovieListAsync()
{
    return await _movieRepository.Query()
        .Select(m => new MovieListItemVm
        {
            Name = m.Name,
            GenreName = m.Genre != null ? m.Genre.Name : "",
            IsAvailable = m.IsAvailable
        })
        .ToListAsync();
}
public async Task<List<MovieCountByGenreVm>>
    GetMovieCountByGenreAsync()
{
    return await _genreRepository.Query()
        .Select(g => new MovieCountByGenreVm
        {
            GenreName = g.Name,
            Count = _movieRepository.Query()
                .Count(m => m.GenreId == g.Id)
        })
        .OrderByDescending(g => g.Count)
        .ToListAsync();
}
    public async Task<List<Movie>> SearchAsync(
    string? keyword,
    int? genreId,
    bool onlyAvailable)
{
    IQueryable<Movie> query = _movieRepository.Query()
        .Include(m => m.Genre);

    if (!string.IsNullOrWhiteSpace(keyword))
    {
        string search = keyword.Trim().ToLower();

        query = query.Where(m =>
            m.Name.ToLower().Contains(search));
    }

    if (genreId.HasValue)
    {
        query = query.Where(m =>
            m.GenreId == genreId.Value);
    }

    if (onlyAvailable)
    {
        query = query.Where(m => m.IsAvailable);
    }

    return await query.ToListAsync();
}
public async Task<bool> CanDeleteGenreAsync(int genreId)
{
    return !await _movieRepository.Query()
        .AnyAsync(m => m.GenreId == genreId);
}
public async Task CompareExecutionAsync()
{
    // Exécution différée
    var query = _movieRepository.Query()
        .Where(m => m.IsAvailable)
        .OrderBy(m => m.Name)
        .Skip(0)
        .Take(5);

    Console.WriteLine(query.ToQueryString());

    // Exécution de la requête SQL
    var movies = await query.ToListAsync();

    // Exécution immédiate
    var allMovies = await _movieRepository.Query()
        .ToListAsync();

    var availableMovies = allMovies
        .Where(m => m.IsAvailable)
        .ToList();
}
    }
}