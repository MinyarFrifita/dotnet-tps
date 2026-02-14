using TP1_2_3_4.Models;

namespace TP1_2_3_4.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        
        public IMovieRepository Movies { get; private set; }
        public IGenreRepository Genres { get; private set; }
        public IRepository<Customer> Customers { get; private set; }
        public IRepository<MembershipType> MembershipTypes { get; private set; }

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Movies = new MovieRepository(_context);
            Genres = new GenreRepository(_context);
            Customers = new Repository<Customer>(_context);
            MembershipTypes = new Repository<MembershipType>(_context);
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
