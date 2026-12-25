using TP2.Models;
using TP2.Repositories;

namespace TP2.Services
{
    public class CustomerService
    {
        private readonly ICustomerRepository _repository;

        public CustomerService(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<Customer> CreateCustomerAsync(string email)
        {
            var customer = new Customer
            {
                Name = email,
                Email = email,
                MembershipTypeId = 1
            };

            return await _repository.AddAsync(customer);
        }

        public async Task DeleteCustomerAsync(Customer customer)
        {
            await _repository.DeleteAsync(customer);
        }
    }
}