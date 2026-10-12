using Microsoft.EntityFrameworkCore;
using QBurger.Core.Interfaces;
using QBurger.Core.Models;
using QBurger.Infrastructure.Data;
using QBurger.QBurger.Core.Interfaces;

namespace QBurger.Infrastructure.Services
{
    public class MenuService : IMenuService
    {
        private readonly ApplicationDbContext _context;

        public MenuService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetMenuByBranchAsync(int branchId)
        {
            // Pull categories -> products -> images/offers/branch-overrides in
            // one query (AsSplitQuery avoids a giant cartesian-product join).
            return await _context.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .Include(c => c.Products.Where(p => p.IsAvailable))
                    .ThenInclude(p => p.Images)
                .Include(c => c.Products)
                    .ThenInclude(p => p.Offers)
                .Include(c => c.Products)
                    .ThenInclude(p => p.BranchProducts.Where(bp => bp.BranchId == branchId))
                .AsSplitQuery()
                .ToListAsync();
        }

        public async Task<Product?> GetProductDetailsAsync(int productId, int branchId)
        {
            return await _context.Products
                .Include(p => p.Images)
                .Include(p => p.Offers)
                .Include(p => p.ProductExtras).ThenInclude(pe => pe.Extra)
                .Include(p => p.BranchProducts.Where(bp => bp.BranchId == branchId))
                .Include(p => p.Reviews.Where(r => r.IsApproved))
                .FirstOrDefaultAsync(p => p.Id == productId);
        }

        public async Task<IEnumerable<Product>> GetBestSellersAsync(int branchId)
        {
            return await _context.Products
                .Where(p => p.IsBestSeller && p.IsAvailable)
                .Include(p => p.Images)
                .Include(p => p.BranchProducts.Where(bp => bp.BranchId == branchId))
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> SearchProductsAsync(string keyword, int branchId)
        {
            keyword = keyword.Trim().ToLower();

            return await _context.Products
                .Where(p => p.IsAvailable &&
                    (p.Name.ToLower().Contains(keyword) ||
                     (p.Description != null && p.Description.ToLower().Contains(keyword))))
                .Include(p => p.Images)
                .Include(p => p.BranchProducts.Where(bp => bp.BranchId == branchId))
                .ToListAsync();
        }

        public async Task<decimal> GetEffectivePriceAsync(int productId, int branchId)
        {
            var product = await _context.Products
                .Include(p => p.Offers)
                .Include(p => p.BranchProducts.Where(bp => bp.BranchId == branchId))
                .FirstOrDefaultAsync(p => p.Id == productId);

            if (product == null)
                throw new KeyNotFoundException($"Product {productId} not found.");

            // Priority: branch-specific price override > active offer > base price
            var branchOverride = product.BranchProducts.FirstOrDefault()?.PriceOverride;
            if (branchOverride.HasValue)
                return branchOverride.Value;

            var activeOffer = product.Offers.FirstOrDefault(o => o.IsCurrentlyValid);
            if (activeOffer != null)
                return activeOffer.DiscountedPrice;

            return product.Price;
        }


        public decimal ComputeEffectivePrice(Product product, int branchId)
        {
            var branchOverride = product.BranchProducts
                .FirstOrDefault(bp => bp.BranchId == branchId)?.PriceOverride;
            if (branchOverride.HasValue)
                return branchOverride.Value;

            var activeOffer = product.Offers.FirstOrDefault(o => o.IsCurrentlyValid);
            if (activeOffer != null)
                return activeOffer.DiscountedPrice;

            return product.Price;
        }

        public async Task<IEnumerable<Product>> GetOffersAsync(int branchId)
        {
            var now = DateTime.UtcNow;

            // Filter on real mapped columns here (IsActive/StartDate/EndDate) - NOT the
            // computed IsCurrentlyValid property, since that can't be translated to SQL.
            return await _context.Products
                .Where(p => p.IsAvailable &&
                    p.Offers.Any(o => o.IsActive && o.StartDate <= now && (o.EndDate == null || o.EndDate >= now)))
                .Include(p => p.Images)
                .Include(p => p.Offers)
                .Include(p => p.BranchProducts.Where(bp => bp.BranchId == branchId))
                .AsSplitQuery()
                .ToListAsync();
        }
    }
}