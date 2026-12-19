
using Application.Dukkan2.Dtos;
using Domain.Dukkan2.Models.ProductModule;
using Application.Dukkan2.Interfaces;
using Application.Dukkan2.Mappings;

namespace Application.Dukkan2.Services
{
    public class CategoryService : ICategoryService
    {
        public readonly ICategoryRepository _category;

        public CategoryService(ICategoryRepository category)
        {
            _category = category;
        }

        public async Task<IReadOnlyList<CategoryDto>> GetAllAsync()
        {
            var list = await _category.GetAllAsync();
            return list.Select(i => i.ToDto()).ToList();
        }

        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            var category = await _category.GetByIdAsync(id);
            return category?.ToDto();
        }

        public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
        {
            var categoryEntity = new Category
            {
                Name = dto.name,
                Description = dto.Description
            };

            await _category.AddAsync(categoryEntity);
            await _category.SaveChangesAsync();

            return categoryEntity.ToDto();
        }

        public async Task<bool> UpdateAsync(int id, UpdateCategoryDto dto)
        {
            var category = await _category.GetByIdAsync(id);

            if (category is null)
                return false;

            category.Name = dto.name;
            category.Description = dto.Description;

            _category.Update(category);
            await _category.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _category.GetByIdAsync(id);

            if (category == null)
                return false;

            _category.Delete(category);
            await _category.SaveChangesAsync();

            return true;
        }
    }
}
