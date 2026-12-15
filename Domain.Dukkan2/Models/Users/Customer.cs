using System.ComponentModel.DataAnnotations;
using Domain.Dukkan2.Models.OrderModule;

namespace Domain.Dukkan2.Models.Users
{
    public class Customer : BaseClass
    {
        [Required(ErrorMessage = "Customer name is required.")]
        public string FullName { get; set; }
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }

        public ICollection<orders> Orders { get; set; } = new HashSet<orders>();
    }
}
