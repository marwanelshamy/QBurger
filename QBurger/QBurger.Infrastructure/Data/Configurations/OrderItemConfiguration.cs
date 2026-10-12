using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QBurger.Core.Models;

namespace QBurger.Infrastructure.Data.Configurations
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.HasOne(oi => oi.Product)
                   .WithMany()
                   .HasForeignKey(oi => oi.ProductId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(oi => oi.Combo)
                   .WithMany()
                   .HasForeignKey(oi => oi.ComboId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(oi => oi.OrderItemExtras)
                   .WithOne(oie => oie.OrderItem)
                   .HasForeignKey(oie => oie.OrderItemId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class OrderItemExtraConfiguration : IEntityTypeConfiguration<OrderItemExtra>
    {
        public void Configure(EntityTypeBuilder<OrderItemExtra> builder)
        {
            builder.HasOne(oie => oie.Extra)
                   .WithMany()
                   .HasForeignKey(oie => oie.ExtraId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}