using QBurger.Core.Models;

namespace QBurger.Core.Interfaces
{
    public interface IMenuService
    {
        // Full menu grouped by category, for a specific branch (so per-branch
        // availability/price overrides and active offers are already applied).
        Task<IEnumerable<Category>> GetMenuByBranchAsync(int branchId);

        Task<Product?> GetProductDetailsAsync(int productId, int branchId);

        Task<IEnumerable<Product>> GetBestSellersAsync(int branchId);

        Task<IEnumerable<Product>> SearchProductsAsync(string keyword, int branchId);

        // Returns the effective price for a product at a branch:
        // branch price override > active offer price > base price.
        Task<decimal> GetEffectivePriceAsync(int productId, int branchId);
        decimal ComputeEffectivePrice(Product product, int branchId);

        Task<IEnumerable<Product>> GetOffersAsync(int branchId);
    }
}