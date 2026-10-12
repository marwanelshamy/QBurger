using QBurger.Core.Models;

namespace QBurger.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Product> Products { get; }
        IRepository<Category> Categories { get; }
        IRepository<Branch> Branches { get; }
        IRepository<Order> Orders { get; }
        IRepository<Offer> Offers { get; }
        IRepository<Combo> Combos { get; }
        IRepository<Extra> Extras { get; }
        IRepository<PromoCode> PromoCodes { get; }
        IRepository<LoyaltyPoint> LoyaltyPoints { get; }
        IRepository<ApplicationUser> ApplicationUsers { get; }
        IRepository<Review> Reviews { get; }   // <-- new
        IRepository<Address> Addresses { get; }

        Task<Order?> GetOrderWithDetailsAsync(int orderId);
        Task<List<Order>> GetOrdersWithDetailsAsync();
        Task<List<int>> GetProductExtraIdsAsync(int productId);
        Task SetProductExtrasAsync(int productId, List<int> extraIds);
        Task<List<Order>> GetOrdersForAnalyticsAsync(DateTime sinceUtc);

        // Reviews with Product + ApplicationUser loaded, for the admin moderation list
        Task<List<Review>> GetReviewsWithDetailsAsync();
        Task<List<Product>> GetProductsWithImagesAsync();
        Task<int> SaveChangesAsync();

        // أوردرات مستخدم معين (لصفحة "طلباتي")
        Task<List<Order>> GetOrdersForUserAsync(string userId);

        // آخر طلب لسه جاري خلال 24 ساعة (للشارة العايمة)
        Task<Order?> GetLatestActiveOrderAsync(string userId);
    }
}