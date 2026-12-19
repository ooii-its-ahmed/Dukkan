
using Domain.Dukkan2.Models.Users;

namespace Application.Dukkan2.Interfaces
{
    public interface ICustomerRepository
    {
        Task<IReadOnlyList<Customer>> GetAllAsync();
        Task<Customer> GetByIdAsync(int id);
        Task<Customer> AddAsync(Customer customer);
        void Update(Customer customer);
        void Delete(Customer customer);
        Task<int> SaveChangesAsync();
    }
}
