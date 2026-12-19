
using Application.Dukkan2.Dtos;
using Domain.Dukkan2.Models.OrderModule;
using Application.Dukkan2.Interfaces;
using Application.Dukkan2.Mappings;

namespace Application.Dukkan2.Services
{
    public class OrderItemsService : IOrderItemsService
    {
        public readonly IOrderItemsRepository _orderItems;

        public OrderItemsService(IOrderItemsRepository orderItems)
        {
            _orderItems = orderItems;
        }

        public async Task<IReadOnlyList<OrderItemsDto>> GetAllAsync()
        {
            var list = await _orderItems.GetAllAsync();
            return list.Select(i => i.ToDto()).ToList();
        }

        public async Task<OrderItemsDto?> GetByIdAsync(int id)
        {
            var orderItems = await _orderItems.GetByIdAsync(id);
            return orderItems?.ToDto();
        }

        public async Task<OrderItemsDto> CreateAsync(CreateOrderItemsDto dto)
        {
            var orderItemsEntity = new OrderItems
            {
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice,
                ProductId = dto.ProductId,
                OrderId = dto.OrderId
            };

            await _orderItems.AddAsync(orderItemsEntity);
            await _orderItems.SaveChangesAsync();

            var saved = await _orderItems.GetByIdAsync(orderItemsEntity.Id);
            return saved.ToDto();
        }

        public async Task<bool> UpdateAsync(int id, UpdateOrderItemsDto dto)
        {
            var orderItems = await _orderItems.GetByIdAsync(id);

            if (orderItems is null)
                return false;

            orderItems.Quantity = dto.Quantity;
            orderItems.UnitPrice = dto.UnitPrice;
            orderItems.ProductId = dto.ProductId;
            orderItems.OrderId = dto.OrderId;

            _orderItems.Update(orderItems);
            await _orderItems.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var orderItems = await _orderItems.GetByIdAsync(id);

            if (orderItems == null)
                return false;

            _orderItems.Delete(orderItems);
            await _orderItems.SaveChangesAsync();

            return true;
        }
    }
}
