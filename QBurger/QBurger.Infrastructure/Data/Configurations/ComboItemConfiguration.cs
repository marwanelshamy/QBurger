using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QBurger.Core.Models;

namespace QBurger.Infrastructure.Data.Configurations
{
    public class ComboItemConfiguration : IEntityTypeConfiguration<ComboItem>
    {
        public void Configure(EntityTypeBuilder<ComboItem> builder)
        {
            builder.HasOne(ci => ci.Combo)
                   .WithMany(c => c.ComboItems)
                   .HasForeignKey(ci => ci.ComboId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Product/Category FKs must NOT cascade-delete a Combo when a Product
            // or Category is removed - restrict instead, force explicit cleanup.
            builder.HasOne(ci => ci.Product)
                   .WithMany()
                   .HasForeignKey(ci => ci.ProductId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ci => ci.Category)
                   .WithMany()
                   .HasForeignKey(ci => ci.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}