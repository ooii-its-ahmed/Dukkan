
using Application.Dukkan2.Dtos;

namespace Application.Dukkan2.Services
{
    public interface IOrderService
    {
        Task<IReadOnlyList<OrderDto>> GetAllAsync();
        Task<OrderDto?> GetByIdAsync(int id);
        Task<OrderDto> CreateAsync(CreateOrderDto dto);
        Task<bool> UpdateAsync(int id, UpdateOrderDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
