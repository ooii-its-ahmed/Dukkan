
using Domain.Dukkan2.Models.OrderModule;

namespace Application.Dukkan2.Interfaces
{
    public interface IOrderRepository
    {
        Task<IReadOnlyList<orders>> GetAllAsync();
        Task<orders> GetByIdAsync(int id);
        Task<orders> AddAsync(orders order);
        void Update(orders order);
        void Delete(orders order);
        Task<int> SaveChangesAsync();
    }
}
