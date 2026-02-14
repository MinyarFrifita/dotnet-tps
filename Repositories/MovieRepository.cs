using Microsoft.EntityFrameworkCore;
using TP1_2_3_4.Models;

namespace TP1_2_3_4.Repositories
{
    public class MovieRepository : Repository<Movie>, IMovieRepository
    {
        public MovieRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Movie>> GetMoviesWithGenreAsync()
        {
            return await _context.Movies
                .Include(m => m.Genre)
                .OrderBy(m => m.Name)
                .ToListAsync();
        }

        public async Task<Movie?> GetMovieWithGenreByIdAsync(int id)
        {
            return await _context.Movies
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<IEnumerable<Movie>> GetMoviesByGenreAsync(int genreId)
        {
            return await _context.Movies
                .Include(m => m.Genre)
                .Where(m => m.GenreId == genreId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetMoviesByPriceRangeAsync(decimal minPrice, decimal maxPrice)
        {
            return await _context.Movies
                .Include(m => m.Genre)
                .Where(m => m.Price >= minPrice && m.Price <= maxPrice)
                .ToListAsync();
        }
    }
}
