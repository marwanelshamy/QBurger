using QBurger.Infrastructure;
using QBurger.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using QBurger.Core.Models;
using QBurger.Middleware;
var builder = WebApplication.CreateBuilder(args);
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

// Container platforms (Render, Railway, Koyeb, Fly) inject the port to listen on via
// PORT and route traffic to it. Without this Kestrel binds its default port and the
// platform's health check never succeeds, so the deploy is marked failed.
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(port))
    builder.WebHost.UseUrls($"http://+:{port}");

// Those platforms also terminate TLS at their edge proxy and forward plain HTTP.
// The app must trust X-Forwarded-Proto, otherwise Request.IsHttps is false and
// UseHttpsRedirection redirects forever while CookieSecurePolicy.Always refuses to
// issue the auth/antiforgery cookies.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedFor;

    // The proxy's address is assigned by the platform and not knowable ahead of time,
    // so the default loopback-only allow-list would drop the headers.
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

// Cookies are marked Secure everywhere except Development, where the "http"
// launch profile has no TLS and CookieSecurePolicy.Always would hard-fail the
// antiforgery system on every form post.
var cookieSecurePolicy = builder.Environment.IsDevelopment()
    ? CookieSecurePolicy.SameAsRequest
    : CookieSecurePolicy.Always;

// Add services to the container.
builder.Services.AddInfrastructure(builder.Configuration, cookieSecurePolicy);
builder.Services.AddControllersWithViews(options =>
{
    // Anti-forgery on every non-GET action by default, so a new POST endpoint is
    // protected even if someone forgets the [ValidateAntiForgeryToken] attribute.
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

builder.Services.AddAntiforgery(options =>
{
    options.Cookie.Name = "QBurger.Antiforgery";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = cookieSecurePolicy;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

builder.Services.AddDistributedMemoryCache(); // required for session storage
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.Name = "QBurger.Session";
    options.Cookie.IsEssential = true;
    options.Cookie.HttpOnly = true;                  // not readable from JS
    options.Cookie.SecurePolicy = cookieSecurePolicy; // HTTPS only outside Development
    options.Cookie.SameSite = SameSiteMode.Lax;      // blocks cross-site cart/CSRF replay
});

// Account lockout stops guessing at one account; this stops a single source from
// spraying many accounts, spamming registrations, or hammering checkout.
// Keyed by client IP, generous enough that a shared NAT won't trip it.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("auth", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 20,
                Window = TimeSpan.FromMinutes(5),
                QueueLimit = 0
            }));

    options.AddPolicy("checkout", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 15,
                Window = TimeSpan.FromMinutes(5),
                QueueLimit = 0
            }));
});

builder.Services.AddHsts(options =>
{
    options.MaxAge = TimeSpan.FromDays(365);
    options.IncludeSubDomains = true;
});

// Keep an upload-shaped request from being used as a cheap memory/disk DoS.
// The image service caps a single file at 5 MB; this caps the whole request.
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 8 * 1024 * 1024;
    options.ValueLengthLimit = 256 * 1024;
});

var app = builder.Build();

// Must run before HSTS, HTTPS redirection and anything else that inspects the scheme,
// so they all see the original https:// request rather than the proxy's http:// hop.
app.UseForwardedHeaders();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseSecurityHeaders();
app.UseRouting();
app.UseStaticFiles();
app.UseSession();
app.UseAuthentication();   // <-- added, must come before UseAuthorization
app.UseAuthorization();
app.UseRateLimiter();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// ... existing code ...

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    // Apply pending migrations at startup. A container host gives us no shell to run
    // `dotnet ef database update` against, so without this the app would boot on an
    // empty database and every query would fail. MigrateAsync is a no-op once the
    // schema is current, and takes an advisory lock so concurrent instances are safe.
    await context.Database.MigrateAsync();

    await SeedData.SeedAsync(context);

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();


    await SeedData.SeedRolesAndAdminAsync(
        roleManager,
        userManager,
        app.Configuration["AdminSeed:Email"],
        app.Configuration["AdminSeed:Password"],
        app.Logger,
        app.Configuration.GetValue<bool>("AdminSeed:ResetPassword"));
}

app.Run();
