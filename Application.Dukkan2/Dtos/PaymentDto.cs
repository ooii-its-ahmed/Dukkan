
namespace Application.Dukkan2.Dtos
{
    public record PaymentDto(
        int id, int amount, string Method,
        DateTime PaidAt, int OrderId);

    public record CreatePaymentDto(
        int amount, string Method,
        DateTime PaidAt, int OrderId);

    public record UpdatePaymentDto(
        int id, int amount, string Method,
        DateTime PaidAt, int OrderId);
}
