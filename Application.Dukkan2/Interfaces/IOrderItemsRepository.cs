
using Domain.Dukkan2.Models.OrderModule;

namespace Application.Dukkan2.Interfaces
{
    public interface IOrderItemsRepository
    {
        Task<IReadOnlyList<OrderItems>> GetAllAsync();
        Task<OrderItems> GetByIdAsync(int id);
        Task<OrderItems> AddAsync(OrderItems orderItems);
        void Update(OrderItems orderItems);
        void Delete(OrderItems orderItems);
        Task<int> SaveChangesAsync();
    }
}
