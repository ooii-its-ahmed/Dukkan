using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.Identity.Client;
using Domain.Dukkan.Models.OrderModule;
using Domain.Dukkan.Models.PaymentModule;
using Domain.Dukkan.Models.Users;
using Domain.Dukkan.Models.ProductModule;
using Domain.Dukkan.Models.OrderModule.OrderEnums;

namespace Infrastructure.Dukkan.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<orders> Orders { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<OrderItems> OrderItems { get; set; }

    }
}
