using TP1_2_3_4.Models;

namespace TP1_2_3_4.Repositories
{
    public interface IGenreRepository : IRepository<Genre>
    {
        Task<IEnumerable<Genre>> GetGenresWithMoviesAsync();
        Task<Genre?> GetGenreWithMoviesByIdAsync(int id);
    }
}
