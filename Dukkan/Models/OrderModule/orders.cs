using System.ComponentModel.DataAnnotations;
using Domain.Dukkan.Models.Users;
using Domain.Dukkan.Models.PaymentModule;

namespace Domain.Dukkan.Models.OrderModule
{
    public class orders : BaseClass
    {
        [Required]
        public DateTime OrderDate { get; set; }
        [Required]
        public string Status { get; set; }
        [Required]
        public int TotalAmount { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        public int PaymentId { get; set; }
        public Payment Payment { get; set; }

        public ICollection<OrderItems> OrderItems { get; set; } = new HashSet<OrderItems>();
    }
}
