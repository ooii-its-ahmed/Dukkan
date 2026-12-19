
using Domain.Dukkan2.Models.ProductModule;
using Application.Dukkan2.Interfaces;
using Infrastructure.Dukkan2.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Dukkan2.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _db;

        public CategoryRepository(ApplicationDbContext context)
        {
            _db = context;
        }

        public async Task<IReadOnlyList<Category>> GetAllAsync()
        {
            return await _db.Categories.ToListAsync();
        }

        public async Task<Category> GetByIdAsync(int id)
        {
            return await _db.Categories.FindAsync(id);
        }

        public async Task<Category> AddAsync(Category category)
        {
            await _db.Categories.AddAsync(category);
            return category;
        }

        public void Update(Category category)
        {
            _db.Categories.Update(category);
        }

        public void Delete(Category category)
        {
            _db.Categories.Remove(category);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _db.SaveChangesAsync();
        }
    }
}
