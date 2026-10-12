using Microsoft.EntityFrameworkCore;
using QBurger.Core.Interfaces;
using QBurger.Core.Models;
using QBurger.Infrastructure.Data;

namespace QBurger.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IRepository<Review>? _reviews;

        private IRepository<Product>? _products;
        private IRepository<Category>? _categories;
        private IRepository<Branch>? _branches;
        private IRepository<Order>? _orders;
        private IRepository<Offer>? _offers;
        private IRepository<Combo>? _combos;
        private IRepository<Extra>? _extras;
        private IRepository<PromoCode>? _promoCodes;
        private IRepository<LoyaltyPoint>? _loyaltyPoints;
        private IRepository<ApplicationUser>? _applicationUsers;
        private IRepository<Address>? _addresses;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public IRepository<Product> Products => _products ??= new Repository<Product>(_context);
        public IRepository<Category> Categories => _categories ??= new Repository<Category>(_context);
        public IRepository<Branch> Branches => _branches ??= new Repository<Branch>(_context);
        public IRepository<Order> Orders => _orders ??= new Repository<Order>(_context);
        public IRepository<Offer> Offers => _offers ??= new Repository<Offer>(_context);
        public IRepository<Combo> Combos => _combos ??= new Repository<Combo>(_context);
        public IRepository<Extra> Extras => _extras ??= new Repository<Extra>(_context);
        public IRepository<PromoCode> PromoCodes => _promoCodes ??= new Repository<PromoCode>(_context);
        public IRepository<LoyaltyPoint> LoyaltyPoints => _loyaltyPoints ??= new Repository<LoyaltyPoint>(_context);
        public IRepository<ApplicationUser> ApplicationUsers => _applicationUsers ??= new Repository<ApplicationUser>(_context);

        public IRepository<Review> Reviews => _reviews ??= new Repository<Review>(_context);
        public IRepository<Address> Addresses => _addresses ??= new Repository<Address>(_context);

        public async Task<Order?> GetOrderWithDetailsAsync(int orderId)
        {
            return await _context.Orders
                .Include(o => o.ApplicationUser)
                .Include(o => o.DeliveryAddress)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Combo)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.OrderItemExtras).ThenInclude(oie => oie.Extra)
                .AsSplitQuery()
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }

        public async Task<List<Order>> GetOrdersWithDetailsAsync()
        {
            return await _context.Orders
                .Include(o => o.ApplicationUser)
                .AsSplitQuery()
                .ToListAsync();
        }

        public async Task<List<int>> GetProductExtraIdsAsync(int productId)
        {
            return await _context.ProductExtras
                .Where(pe => pe.ProductId == productId)
                .Select(pe => pe.ExtraId)
                .ToListAsync();
        }

        public async Task SetProductExtrasAsync(int productId, List<int> extraIds)
        {
            var existing = await _context.ProductExtras
                .Where(pe => pe.ProductId == productId)
                .ToListAsync();

            _context.ProductExtras.RemoveRange(existing);

            foreach (var extraId in extraIds)
            {
                _context.ProductExtras.Add(new ProductExtra { ProductId = productId, ExtraId = extraId });
            }

            // Self-contained save here (rather than leaving it to the caller) -
            // this action has no other related entities that need to commit
            // together with it, unlike the order-placement transaction in Step 8.
            await _context.SaveChangesAsync();
        }

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

        public void Dispose() => _context.Dispose();

        public async Task<List<Order>> GetOrdersForAnalyticsAsync(DateTime sinceUtc)
        {
            return await _context.Orders
                .Where(o => o.CreatedAt >= sinceUtc && o.Status != Core.Enums.OrderStatus.Cancelled)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                .AsSplitQuery()
                .ToListAsync();
        }

        public async Task<List<Review>> GetReviewsWithDetailsAsync()
        {
            return await _context.Reviews
                .Include(r => r.Product)
                .Include(r => r.ApplicationUser)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Product>> GetProductsWithImagesAsync()
        {
            return await _context.Products
                .Include(p => p.Images)
                .ToListAsync();
        }

        public async Task<List<Order>> GetOrdersForUserAsync(string userId)
        {
            return await _context.Orders
                .Where(o => o.ApplicationUserId == userId)
                .Include(o => o.Branch)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Combo)
                .AsSplitQuery()
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<Order?> GetLatestActiveOrderAsync(string userId)
        {
            var cutoff = DateTime.UtcNow.AddHours(-24);

            return await _context.Orders
                .AsNoTracking()
                .Where(o => o.ApplicationUserId == userId
                            && o.CreatedAt >= cutoff
                            && o.Status != Core.Enums.OrderStatus.Completed
                            && o.Status != Core.Enums.OrderStatus.Cancelled)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefaultAsync();
        }
    }
}