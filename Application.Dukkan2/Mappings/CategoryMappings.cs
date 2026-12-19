
using Application.Dukkan2.Dtos;
using Domain.Dukkan2.Models.ProductModule;

namespace Application.Dukkan2.Mappings
{
    public static class CategoryMappings
    {
        public static CategoryDto ToDto(this Category c) => new CategoryDto(
            c.Id, c.Name, c.Description);
    }
}
