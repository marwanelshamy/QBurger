using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QBurger.Core.Models;

namespace QBurger.Infrastructure.Data.Configurations
{
    public class ProductExtraConfiguration : IEntityTypeConfiguration<ProductExtra>
    {
        public void Configure(EntityTypeBuilder<ProductExtra> builder)
        {
            builder.HasKey(pe => new { pe.ProductId, pe.ExtraId });

            builder.HasOne(pe => pe.Product)
                   .WithMany(p => p.ProductExtras)
                   .HasForeignKey(pe => pe.ProductId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(pe => pe.Extra)
                   .WithMany(e => e.ProductExtras)
                   .HasForeignKey(pe => pe.ExtraId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}