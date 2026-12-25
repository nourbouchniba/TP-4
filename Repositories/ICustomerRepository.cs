using TP2.Models;

namespace TP2.Repositories
{
    public interface ICustomerRepository
    {
        Task<Customer> AddAsync(Customer customer);
        Task DeleteAsync(Customer customer);
        
    }
    
}