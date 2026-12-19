using Domain.Dukkan2.Models.ProductModule;

namespace Application.Dukkan2.Interfaces
{
    public interface ICategoryRepository
    {
        Task<IReadOnlyList<Category>> GetAllAsync();
        Task<Category> GetByIdAsync(int id);
        Task<Category> AddAsync(Category category);
        void Update(Category category);
        void Delete(Category category);
        Task<int> SaveChangesAsync();
    }
}
