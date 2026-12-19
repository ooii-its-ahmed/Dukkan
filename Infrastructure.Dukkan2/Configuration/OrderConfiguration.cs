
using Domain.Dukkan2.Models.OrderModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Dukkan2.Configuration
{
    public class OrderConfiguration : IEntityTypeConfiguration<orders>
    {
        public void Configure(EntityTypeBuilder<orders> builder)
        {
            builder.HasKey(o => o.Id);

            builder.Property(o => o.OrderDate)
                   .IsRequired();

            builder.Property(o => o.Status)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(o => o.TotalAmount)
                   .IsRequired();

            builder.HasMany(o => o.OrderItems)
                   .WithOne(oi => oi.Order)
                   .HasForeignKey(oi => oi.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
