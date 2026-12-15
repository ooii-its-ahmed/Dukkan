using System.ComponentModel.DataAnnotations;
using Domain.Dukkan.Models.OrderModule;

namespace Domain.Dukkan.Models.ProductModule
{
    public class Product : BaseClass
    {
        [Required(ErrorMessage = "Product name is required.")]
        public string Name { get; set; }
        public string? Description { get; set; }
        [Required(ErrorMessage = "Price is required.")]
        public decimal Price { get; set; }
        [Required(ErrorMessage = "Stock quantity is required.")]
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public ICollection<OrderItems> OrderItems { get; set; } = new HashSet<OrderItems>();
    }
}
