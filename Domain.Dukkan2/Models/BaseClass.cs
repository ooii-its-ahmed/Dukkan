using System.ComponentModel.DataAnnotations;

namespace Domain.Dukkan2.Models
{
    public class BaseClass
    {
        [Required]
        public int Id { get; set; }
    }
}
