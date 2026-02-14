using Microsoft.EntityFrameworkCore;
using TP1_2_3_4.Models;

namespace TP1_2_3_4.Repositories
{
    public class GenreRepository : Repository<Genre>, IGenreRepository
    {
        public GenreRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Genre>> GetGenresWithMoviesAsync()
        {
            return await _context.Genres
                .Include(g => g.Movies)
                .OrderBy(g => g.Name)
                .ToListAsync();
        }

        public async Task<Genre?> GetGenreWithMoviesByIdAsync(int id)
        {
            return await _context.Genres
                .Include(g => g.Movies)
                .FirstOrDefaultAsync(g => g.Id == id);
        }
    }
}
