using TP1_2_3_4.Models;

namespace TP1_2_3_4.Repositories
{
    public interface IMovieRepository : IRepository<Movie>
    {
        Task<IEnumerable<Movie>> GetMoviesWithGenreAsync();
        Task<Movie?> GetMovieWithGenreByIdAsync(int id);
        Task<IEnumerable<Movie>> GetMoviesByGenreAsync(int genreId);
        Task<IEnumerable<Movie>> GetMoviesByPriceRangeAsync(decimal minPrice, decimal maxPrice);
    }
}
