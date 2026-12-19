
namespace Application.Dukkan2.Dtos
{
    public record OrderItemsDto(
        int id, int Quantity, int UnitPrice,
        int ProductId, string ProductName, int OrderId);

    public record CreateOrderItemsDto(
        int Quantity, int UnitPrice,
        int ProductId, int OrderId);

    public record UpdateOrderItemsDto(
        int id, int Quantity, int UnitPrice,
        int ProductId, int OrderId);
}
