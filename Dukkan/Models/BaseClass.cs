using System.ComponentModel.DataAnnotations;

namespace Domain.Dukkan.Models
{
    public class BaseClass
    {
        [Required]
        public int Id { get; set; }
    }
}
