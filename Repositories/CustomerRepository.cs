using Microsoft.EntityFrameworkCore;
using TP1_2_3_4.Models;

namespace TP1_2_3_4.Repositories
{
    public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
    {
        private readonly ApplicationDbContext _context;

        public CustomerRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Customer>> GetAllWithMembershipAsync()
        {
            return await _context.Customers
                .Include(c => c.MembershipType)
                .ToListAsync();
        }

        public async Task<Customer?> GetByIdWithMembershipAsync(int id)
        {
            return await _context.Customers
                .Include(c => c.MembershipType)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
