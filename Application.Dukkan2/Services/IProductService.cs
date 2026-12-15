using Application.Dukkan2.Dtos;
using System;
using System.Collections.Generic;
using System.Text;
using Domain.Dukkan2.Models.ProductModule;


namespace Application.Dukkan2.Services
{
    internal interface IProductService
    {
        Task<IReadOnlyList<ProductDto>> GetAllAsync();
        Task<ProductDto?> GetByIdAsync(int id);
        Task<ProductDto> CreateAsync(CreateProductDto dto);
        Task<bool> UpdateAsync(int id, UpdateProductDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
