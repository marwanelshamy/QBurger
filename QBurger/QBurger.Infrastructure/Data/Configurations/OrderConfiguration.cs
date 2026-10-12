using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QBurger.Core.Models;

namespace QBurger.Infrastructure.Data.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasIndex(o => o.OrderNumber).IsUnique();

            // Deleting a customer/branch/promo must NEVER cascade-delete order history.
            builder.HasOne(o => o.ApplicationUser)
                   .WithMany(u => u.Orders)
                   .HasForeignKey(o => o.ApplicationUserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.Branch)
                   .WithMany(b => b.Orders)
                   .HasForeignKey(o => o.BranchId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.DeliveryAddress)
                   .WithMany()
                   .HasForeignKey(o => o.DeliveryAddressId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.PromoCode)
                   .WithMany(p => p.Orders)
                   .HasForeignKey(o => o.PromoCodeId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Order -> OrderItems IS safe to cascade: items only make sense
            // as part of their parent order.
            builder.HasMany(o => o.OrderItems)
                   .WithOne(oi => oi.Order)
                   .HasForeignKey(oi => oi.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}