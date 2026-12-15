using System.ComponentModel.DataAnnotations;

namespace Domain.Dukkan2.Models.ProductModule
{
    public class Category : BaseClass
    {
        [Required(ErrorMessage = "Category name is required.")]
        public string Name { get; set; }
        public string? Description { get; set; }
        public ICollection<Product> Products { get; set; } = new HashSet<Product>();
    }
}
