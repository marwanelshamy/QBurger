using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QBurger.Core.Models;

namespace QBurger.Infrastructure.Data.Configurations
{
    public class BranchProductConfiguration : IEntityTypeConfiguration<BranchProduct>
    {
        public void Configure(EntityTypeBuilder<BranchProduct> builder)
        {
            // A product should only appear once per branch
            builder.HasIndex(bp => new { bp.BranchId, bp.ProductId }).IsUnique();

            builder.HasOne(bp => bp.Branch)
                   .WithMany(b => b.BranchProducts)
                   .HasForeignKey(bp => bp.BranchId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(bp => bp.Product)
                   .WithMany(p => p.BranchProducts)
                   .HasForeignKey(bp => bp.ProductId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}