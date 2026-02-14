using TP1_2_3_4.Models;

namespace TP1_2_3_4.Repositories
{
    public interface ICustomerRepository : IGenericRepository<Customer>
    {
        Task<IEnumerable<Customer>> GetAllWithMembershipAsync();
        Task<Customer?> GetByIdWithMembershipAsync(int id);
    }
}
