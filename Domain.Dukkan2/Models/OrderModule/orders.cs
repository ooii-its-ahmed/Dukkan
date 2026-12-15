using System.ComponentModel.DataAnnotations;
using Domain.Dukkan2.Models.Users;
using Domain.Dukkan2.Models.PaymentModule;

namespace Domain.Dukkan2.Models.OrderModule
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
        public Payment Payment { get; set; }

        public ICollection<OrderItems> OrderItems { get; set; } = new HashSet<OrderItems>();
    }
}
