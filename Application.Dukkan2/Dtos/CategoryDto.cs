
namespace Application.Dukkan2.Dtos
{
    public record CategoryDto(
        int id, string name, string? Description);

    public record CreateCategoryDto(
        string name, string? Description);

    public record UpdateCategoryDto(
        int id, string name, string? Description);
}
