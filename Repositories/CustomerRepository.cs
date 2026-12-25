using TP2.Data;
using TP2.Models;

namespace TP2.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly RentalDbContext _db;

        public CustomerRepository(RentalDbContext db)
        {
            _db = db;
        }

        public async Task<Customer> AddAsync(Customer customer)
        {
            _db.Customers.Add(customer);
            await _db.SaveChangesAsync();

            return customer;
        }

        public async Task DeleteAsync(Customer customer)
        {
            _db.Customers.Remove(customer);
            await _db.SaveChangesAsync();
        }
    }
}