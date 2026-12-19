
using Application.Dukkan2.Dtos;
using Domain.Dukkan2.Models.OrderModule;

namespace Application.Dukkan2.Mappings
{
    public static class OrderItemsMappings
    {
        public static OrderItemsDto ToDto(this OrderItems o) => new OrderItemsDto(
            o.Id, o.Quantity, o.UnitPrice,
            o.ProductId, o.Product.Name, o.OrderId);
    }
}
