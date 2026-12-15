using System;
using System.Collections.Generic;
using System.Text;
using Domain.Dukkan2.Models.ProductModule;

namespace Application.Dukkan2.Dtos
{
    public record ProductDto(
        int id, string name, String? Description, 
        decimal price, int StockQuantity, string CategoryName);
    
    public record CreateProductDto(
        string name, String? Description,
        decimal price, int StockQuantity, int CategoryId);
    
    public record UpdateProductDto(
        int id, string name, String? Description,
        decimal price, int StockQuantity, int CategoryId);
}
