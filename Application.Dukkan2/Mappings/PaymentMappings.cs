
using Application.Dukkan2.Dtos;
using Domain.Dukkan2.Models.PaymentModule;

namespace Application.Dukkan2.Mappings
{
    public static class PaymentMappings
    {
        public static PaymentDto ToDto(this Payment p) => new PaymentDto(
            p.Id, p.amount, p.Method, p.PaidAt, p.OrderId);
    }
}
