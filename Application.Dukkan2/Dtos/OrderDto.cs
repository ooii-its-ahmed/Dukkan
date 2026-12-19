
namespace Application.Dukkan2.Dtos
{
    public record OrderDto(
        int id, DateTime OrderDate, string Status,
        int TotalAmount, int CustomerId, string CustomerName);

    public record CreateOrderDto(
        DateTime OrderDate, string Status,
        int TotalAmount, int CustomerId);

    public record UpdateOrderDto(
        int id, DateTime OrderDate, string Status,
        int TotalAmount, int CustomerId);
}
