using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.Identity.Client;
using Domain.Dukkan2.Models.OrderModule;
using Domain.Dukkan2.Models.PaymentModule;
using Domain.Dukkan2.Models.Users;
using Domain.Dukkan2.Models.ProductModule;
using Domain.Dukkan2.Models.OrderModule.OrderEnums;

namespace Infrastructure.Dukkan2.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<orders> Orders { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<OrderItems> OrderItems { get; set; }

    }
}
