using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QBurger.Core.Interfaces;
using QBurger.Core.Models;
using QBurger.Infrastructure.Data;
using QBurger.Infrastructure.Repositories;
using QBurger.Infrastructure.Services;
using QBurger.QBurger.Infrastructure.Services;

namespace QBurger.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration,
            CookieSecurePolicy cookieSecurePolicy = CookieSecurePolicy.Always)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException(
                    "ConnectionStrings:DefaultConnection مش مضبوط. ضيفه في User Secrets (محليًا) أو Environment Variable (على السيرفر).");

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(connectionString, npgsql =>
                    // Neon's free tier suspends the compute after a few minutes idle and
                    // Render's free web service sleeps too, so the first query after a
                    // cold start can fail while the database wakes. Retry instead of
                    // showing the customer an error page.
                    npgsql.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorCodesToAdd: null)));
            services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 10;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false; // length carries the strength
                options.Password.RequiredUniqueChars = 4;

                options.User.RequireUniqueEmail = true;

                // Throttles online password guessing: 5 bad attempts locks the
                // account for 15 minutes. Requires lockoutOnFailure: true at sign-in.
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                options.Lockout.AllowedForNewUsers = true;
            })
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

            services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";

                options.Cookie.Name = "QBurger.Auth";
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = cookieSecurePolicy;
                options.Cookie.SameSite = SameSiteMode.Lax;

                options.ExpireTimeSpan = TimeSpan.FromHours(8);
                options.SlidingExpiration = true;
            });

            // Re-validate the security stamp often, so a password change or a role
            // revocation invalidates sessions in minutes rather than hours.
            services.Configure<SecurityStampValidatorOptions>(options =>
                options.ValidationInterval = TimeSpan.FromMinutes(15));

            services.AddHttpContextAccessor();

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IMenuService, MenuService>();
            services.AddScoped<ICartService, CartService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IImageUploadService, LocalImageUploadService>();
            services.AddScoped<IInvoiceService, InvoiceService>();
            return services;
        }
    }
}