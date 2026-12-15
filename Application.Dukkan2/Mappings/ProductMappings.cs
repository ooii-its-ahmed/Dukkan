using Application.Dukkan2.Dtos;
using Domain.Dukkan2.Models.ProductModule;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Application.Dukkan2.Mappings
{
    public static class ProductMappings
    {
        public static ProductDto ToDto(this Product p) => new ProductDto(
            p.Id, p.Name, p.Description, p.Price, p.StockQuantity, p.Category.Name);
    }
}
