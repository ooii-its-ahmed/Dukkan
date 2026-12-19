
namespace Application.Dukkan2.Dtos
{
    public record CustomerDto(
        int id, string FullName, string Email,
        string? Phone, string? Address);

    public record CreateCustomerDto(
        string FullName, string Email,
        string? Phone, string? Address);

    public record UpdateCustomerDto(
        int id, string FullName, string Email,
        string? Phone, string? Address);
}
