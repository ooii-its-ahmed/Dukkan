
using Application.Dukkan2.Dtos;
using Domain.Dukkan2.Models.OrderModule;

namespace Application.Dukkan2.Mappings
{
    public static class OrderMappings
    {
        public static OrderDto ToDto(this orders o) => new OrderDto(
            o.Id, o.OrderDate, o.Status, o.TotalAmount,
            o.CustomerId, o.Customer.FullName);
    }
}
