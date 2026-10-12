using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using QBurger.Core.Models;

namespace QBurger.Infrastructure.Data
{
    // Inherits IdentityDbContext so ApplicationUser + Roles + Claims tables
    // are created automatically alongside our own tables.
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
        {
            public ApplicationDbContext CreateDbContext(string[] args)
            {
                // The connection string is intentionally absent from appsettings.json,
                // so read the same sources the app does: User Secrets locally,
                // environment variables on a server/build agent.
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: true)
                    .AddUserSecrets(typeof(ApplicationDbContext).Assembly, optional: true)
                    .AddEnvironmentVariables()
                    .Build();

                var connectionString = configuration.GetConnectionString("DefaultConnection");
                if (string.IsNullOrWhiteSpace(connectionString))
                    throw new InvalidOperationException(
                        "ConnectionStrings:DefaultConnection not found. Add it to User Secrets or set it as an environment variable.");

                var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
                optionsBuilder.UseSqlServer(connectionString);

                return new ApplicationDbContext(optionsBuilder.Options);
            }
        }

        public DbSet<Branch> Branches => Set<Branch>();
        public DbSet<BranchProduct> BranchProducts => Set<BranchProduct>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductImage> ProductImages => Set<ProductImage>();
        public DbSet<Extra> Extras => Set<Extra>();
        public DbSet<ProductExtra> ProductExtras => Set<ProductExtra>();
        public DbSet<Offer> Offers => Set<Offer>();
        public DbSet<Combo> Combos => Set<Combo>();
        public DbSet<ComboItem> ComboItems => Set<ComboItem>();
        public DbSet<Address> Addresses => Set<Address>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<OrderItemExtra> OrderItemExtras => Set<OrderItemExtra>();
        public DbSet<PromoCode> PromoCodes => Set<PromoCode>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<LoyaltyPoint> LoyaltyPoints => Set<LoyaltyPoint>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); // must run first for Identity tables

            // Loads every IEntityTypeConfiguration<T> in this assembly
            // (see Configurations/ folder) instead of one giant method.
            builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}