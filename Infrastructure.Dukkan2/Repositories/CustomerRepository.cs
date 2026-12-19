
using Domain.Dukkan2.Models.Users;
using Application.Dukkan2.Interfaces;
using Infrastructure.Dukkan2.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Dukkan2.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ApplicationDbContext _db;

        public CustomerRepository(ApplicationDbContext context)
        {
            _db = context;
        }

        public async Task<IReadOnlyList<Customer>> GetAllAsync()
        {
            return await _db.Customers.ToListAsync();
        }

        public async Task<Customer> GetByIdAsync(int id)
        {
            return await _db.Customers.FindAsync(id);
        }

        public async Task<Customer> AddAsync(Customer customer)
        {
            await _db.Customers.AddAsync(customer);
            return customer;
        }

        public void Update(Customer customer)
        {
            _db.Customers.Update(customer);
        }

        public void Delete(Customer customer)
        {
            _db.Customers.Remove(customer);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _db.SaveChangesAsync();
        }
    }
}
