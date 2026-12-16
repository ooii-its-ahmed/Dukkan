using System;
using System.Collections.Generic;
using System.Text;
using Domain.Dukkan2.Models.ProductModule;
using Application.Dukkan2.Interfaces;
using Infrastructure.Dukkan2.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Dukkan2.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _db;
        public ProductRepository(ApplicationDbContext context)
        {
            _db = context;
        }
        public async Task<IReadOnlyList<Product>> GetAllAsync()
        {
            return await _db.Products
                .Include(p => p.Category)
                .ToListAsync();
        }
        public async Task<Product> GetProductAsync(int id)
        {
            return await _db.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
        public async Task<Product> AddAsync(Product product)
        {
            await _db.Products.AddAsync(product);
            return product;
        }

        public async Task<Product> GetByIdAsync(int id)
        {
            return await _db.Products
                .FindAsync(id);
        }
        public void Update(Product product)
        {
            _db.Products.Update(product);
        }
        public void Delete(Product product)
        {
            _db.Products.Remove(product);
        }
        public async Task<int> SaveChangesAsync()
        {
            return await _db.SaveChangesAsync();
        }
    }
}
