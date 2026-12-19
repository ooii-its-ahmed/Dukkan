
using Application.Dukkan2.Dtos;

namespace Application.Dukkan2.Services
{
    public interface IOrderItemsService
    {
        Task<IReadOnlyList<OrderItemsDto>> GetAllAsync();
        Task<OrderItemsDto?> GetByIdAsync(int id);
        Task<OrderItemsDto> CreateAsync(CreateOrderItemsDto dto);
        Task<bool> UpdateAsync(int id, UpdateOrderItemsDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
