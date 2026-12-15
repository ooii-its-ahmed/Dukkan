using System;
using System.Collections.Generic;
using System.Text;
using Domain.Dukkan2.Models.ProductModule;
using Domain.Dukkan2.Models.OrderModule;
using Domain.Dukkan2.Models.Users;
using Domain.Dukkan2.Models.PaymentModule;
using Domain.Dukkan2.Models.OrderModule.OrderEnums;

namespace Application.Dukkan2.Interfaces
{
    public interface IProductRepository
    {
        Task<IReadOnlyList<Product>> GetAllAsync();
        Task<Product> GetByIdAsync(int id);

        Task<Product> GetProductAsync(int id);
        Task<Product> AddAsync(Product product);
        void Update(Product product);
        void Delete(Product product);
        Task<int> SaveChangesAsync();
    }
}
