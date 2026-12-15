using Application.Dukkan2.Dtos;
using System;
using System.Collections.Generic;
using System.Text;
using Domain.Dukkan2.Models.ProductModule;
using Application.Dukkan2.Interfaces;
using Application.Dukkan2.Mappings;

namespace Application.Dukkan2.Services
{
    internal class ProductService : IProductService
    {

        public readonly IProductRepository _product;

        public ProductService(IProductRepository product)
        {
            _product = product;
        }

        public async Task<IReadOnlyList<ProductDto>> GetAllAsync()
        {
            var list = await _product.GetAllAsync();
            return list.Select(i => i.ToDto()).ToList();
        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var product = await _product.GetProductAsync(id);
            return product?.ToDto();
        }


        public async Task<ProductDto> CreateAsync(CreateProductDto dto)
        {
            var productEntity = new Product
            {
                Name = dto.name,
                Description = dto.Description,
                Price = dto.price,
                StockQuantity = dto.StockQuantity,
                CategoryId = dto.CategoryId
            };
            await _product.AddAsync(productEntity);
            await _product.SaveChangesAsync();

            var saved = await _product.GetByIdAsync(productEntity.Id);
            return saved.ToDto();
        }

        public async Task<bool> UpdateAsync(int id, UpdateProductDto dto)
        {
            var product = await _product.GetByIdAsync(id);
            if (product is null)
                return false;

            product.Name = dto.name;
            product.Description = dto.Description;
            product.Price = dto.price;
            product.StockQuantity = dto.StockQuantity;
            product.CategoryId = dto.CategoryId;

            _product.Update(product);
            await _product.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _product.GetByIdAsync(id);
            if (product == null)
                return false;

            _product.Delete(product);
            await _product.SaveChangesAsync();
            return true;
        }

    }
}
