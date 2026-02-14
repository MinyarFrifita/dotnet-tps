using Microsoft.EntityFrameworkCore;
using TP1_2_3_4.Models;
using TP1_2_3_4.Repositories;

namespace TP1_2_3_4.Services
{
    public class LinqService : ILinqService
    {
        private readonly IUnitOfWork _unitOfWork;

        public LinqService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // 1. Tous les films triés par nom
        public async Task<IEnumerable<Movie>> GetMoviesOrderedByNameAsync()
        {
            var movies = await _unitOfWork.Movies.GetMoviesWithGenreAsync();
            return movies.OrderBy(m => m.Name);
        }

        // 2. Tous les films triés par prix décroissant
        public async Task<IEnumerable<Movie>> GetMoviesOrderedByPriceDescAsync()
        {
            var movies = await _unitOfWork.Movies.GetMoviesWithGenreAsync();
            return movies.OrderByDescending(m => m.Price);
        }

        // 3. Films d'un genre spécifique
        public async Task<IEnumerable<Movie>> GetMoviesByGenreAsync(string genreName)
        {
            var movies = await _unitOfWork.Movies.GetMoviesWithGenreAsync();
            return movies.Where(m => m.Genre != null && m.Genre.Name == genreName);
        }

        // 4. Films sortis après une certaine date
        public async Task<IEnumerable<Movie>> GetMoviesReleasedAfterAsync(DateTime date)
        {
            var movies = await _unitOfWork.Movies.GetMoviesWithGenreAsync();
            return movies.Where(m => m.ReleaseDate > date);
        }

        // 5. Top 5 des films les plus chers
        public async Task<IEnumerable<Movie>> GetTop5MostExpensiveMoviesAsync()
        {
            var movies = await _unitOfWork.Movies.GetMoviesWithGenreAsync();
            return movies.OrderByDescending(m => m.Price).Take(5);
        }

        // 6. Nombre de films par genre
        public async Task<Dictionary<string, int>> GetMovieCountByGenreAsync()
        {
            var movies = await _unitOfWork.Movies.GetMoviesWithGenreAsync();
            return movies
                .Where(m => m.Genre != null)
                .GroupBy(m => m.Genre!.Name)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        // 7. Prix moyen des films
        public async Task<decimal> GetAveragePriceAsync()
        {
            var movies = await _unitOfWork.Movies.GetAllAsync();
            return movies.Any() ? movies.Average(m => m.Price) : 0;
        }

        // 8. Projection : Noms et prix uniquement
        public async Task<IEnumerable<object>> GetMovieNamesAndPricesAsync()
        {
            var movies = await _unitOfWork.Movies.GetMoviesWithGenreAsync();
            return movies.Select(m => new
            {
                m.Name,
                m.Price,
                Genre = m.Genre?.Name
            });
        }

        // 9. Films groupés par genre
        public async Task<IEnumerable<IGrouping<string, Movie>>> GetMoviesGroupedByGenreAsync()
        {
            var movies = await _unitOfWork.Movies.GetMoviesWithGenreAsync();
            return movies
                .Where(m => m.Genre != null)
                .GroupBy(m => m.Genre!.Name);
        }

        // 10. Film le plus cher
        public async Task<Movie?> GetMostExpensiveMovieAsync()
        {
            var movies = await _unitOfWork.Movies.GetMoviesWithGenreAsync();
            return movies.OrderByDescending(m => m.Price).FirstOrDefault();
        }
    }
}
