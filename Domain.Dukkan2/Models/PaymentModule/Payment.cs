using System.ComponentModel.DataAnnotations;
using Domain.Dukkan2.Models.OrderModule;

namespace Domain.Dukkan2.Models.PaymentModule
{
    public class Payment : BaseClass
    {
        [Required]
        public int amount { get; set; }
        [Required]
        public String Method { get; set; }
        [Required]
        public DateTime PaidAt { get; set; }
        public int OrderId { get; set; }
        public orders Order { get; set; }
    }
}
