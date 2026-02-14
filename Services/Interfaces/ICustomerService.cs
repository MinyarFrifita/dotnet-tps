namespace TP1_2_3_4.Services
{
    public interface ICustomerService
    {
        Task<IEnumerable<Models.Customer>> GetAllCustomersAsync();
        Task<Models.Customer?> GetCustomerByIdAsync(int id);
        Task AddCustomerAsync(Models.Customer customer);
        Task UpdateCustomerAsync(Models.Customer customer);
        Task DeleteCustomerAsync(int id);
        Task<IEnumerable<Models.Customer>> GetSubscribedCustomersWithDiscountAsync();
        Task<IEnumerable<Models.MembershipType>> GetAllMembershipTypesAsync();
    }
}
