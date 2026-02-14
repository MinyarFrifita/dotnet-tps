using TP1_2_3_4.Models;

namespace TP1_2_3_4.Repositories
{
    public class MembershipTypeRepository : GenericRepository<MembershipType>, IMembershipTypeRepository
    {
        public MembershipTypeRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
