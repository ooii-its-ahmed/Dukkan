
using Application.Dukkan2.Dtos;
using Domain.Dukkan2.Models.OrderModule;
using Application.Dukkan2.Interfaces;
using Application.Dukkan2.Mappings;

namespace Application.Dukkan2.Services
{
    public class OrderService : IOrderService
    {
        public readonly IOrderRepository _order;

        public OrderService(IOrderRepository order)
        {
            _order = order;
        }

        public async Task<IReadOnlyList<OrderDto>> GetAllAsync()
        {
            var list = await _order.GetAllAsync();
            return list.Select(i => i.ToDto()).ToList();
        }

        public async Task<OrderDto?> GetByIdAsync(int id)
        {
            var order = await _order.GetByIdAsync(id);
            return order?.ToDto();
        }

        public async Task<OrderDto> CreateAsync(CreateOrderDto dto)
        {
            var orderEntity = new orders
            {
                OrderDate = dto.OrderDate,
                Status = dto.Status,
                TotalAmount = dto.TotalAmount,
                CustomerId = dto.CustomerId
            };

            await _order.AddAsync(orderEntity);
            await _order.SaveChangesAsync();

            var saved = await _order.GetByIdAsync(orderEntity.Id);
            return saved.ToDto();
        }

        public async Task<bool> UpdateAsync(int id, UpdateOrderDto dto)
        {
            var order = await _order.GetByIdAsync(id);

            if (order is null)
                return false;

            order.OrderDate = dto.OrderDate;
            order.Status = dto.Status;
            order.TotalAmount = dto.TotalAmount;
            order.CustomerId = dto.CustomerId;

            _order.Update(order);
            await _order.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var order = await _order.GetByIdAsync(id);

            if (order == null)
                return false;

            _order.Delete(order);
            await _order.SaveChangesAsync();

            return true;
        }
    }
}
