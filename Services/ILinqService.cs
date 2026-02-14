using TP1_2_3_4.Models;

namespace TP1_2_3_4.Services
{
    public interface ILinqService
    {
        Task<IEnumerable<Movie>> GetMoviesOrderedByNameAsync();
        Task<IEnumerable<Movie>> GetMoviesOrderedByPriceDescAsync();
        Task<IEnumerable<Movie>> GetMoviesByGenreAsync(string genreName);
        Task<IEnumerable<Movie>> GetMoviesReleasedAfterAsync(DateTime date);
        Task<IEnumerable<Movie>> GetTop5MostExpensiveMoviesAsync();
        Task<Dictionary<string, int>> GetMovieCountByGenreAsync();
        Task<decimal> GetAveragePriceAsync();
        Task<IEnumerable<object>> GetMovieNamesAndPricesAsync();
        Task<IEnumerable<IGrouping<string, Movie>>> GetMoviesGroupedByGenreAsync();
        Task<Movie?> GetMostExpensiveMovieAsync();
    }
}
