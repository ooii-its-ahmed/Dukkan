using System.ComponentModel.DataAnnotations;
using Domain.Dukkan.Models.ProductModule;

namespace Domain.Dukkan.Models.OrderModule
{
    public class OrderItems : BaseClass
    {
        [Required]
        public int Quantity { get; set; }
        [Required]
        public int UnitPrice { get; set; }
        [Required]
        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int OrderId { get; set; }
        public orders Order { get; set; }
    }
}
