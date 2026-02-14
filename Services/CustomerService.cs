using TP1_2_3_4.Models;
using TP1_2_3_4.Repositories;

namespace TP1_2_3_4.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CustomerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
        {
            return await _unitOfWork.Customers.GetAllWithMembershipAsync();
        }

        public async Task<Customer?> GetCustomerByIdAsync(int id)
        {
            return await _unitOfWork.Customers.GetByIdWithMembershipAsync(id);
        }

        public async Task AddCustomerAsync(Customer customer)
        {
            await _unitOfWork.Customers.AddAsync(customer);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateCustomerAsync(Customer customer)
        {
            await _unitOfWork.Customers.UpdateAsync(customer);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteCustomerAsync(int id)
        {
            await _unitOfWork.Customers.DeleteAsync(id);
            await _unitOfWork.SaveAsync();
        }

        // TP4 - LINQ Query 4: Clients abonnés à la newsletter avec remise > 10%
        public async Task<IEnumerable<Customer>> GetSubscribedCustomersWithDiscountAsync()
        {
            var customers = await _unitOfWork.Customers.GetAllWithMembershipAsync();
            return customers
                .Where(c => c.IsSubscribed && 
                           c.MembershipType != null && 
                           c.MembershipType.DiscountRate > 10)
                .ToList();
        }

        public async Task<IEnumerable<MembershipType>> GetAllMembershipTypesAsync()
        {
            return await _unitOfWork.MembershipTypes.GetAllAsync();
        }
    }
}
