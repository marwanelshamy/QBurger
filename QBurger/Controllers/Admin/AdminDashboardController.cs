using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QBurger.Core.Enums;
using QBurger.Core.Interfaces;
using QBurger.Shared.Constants;
using QBurger.ViewModels.Admin;

namespace QBurger.Controllers.Admin
{
    [Authorize(Roles = Roles.SuperAdmin)]
    [Route("Admin/Dashboard")]
    public class AdminDashboardController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdminDashboardController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET /Admin/Dashboard
        [Route("")]
        public async Task<IActionResult> Index()
        {
            var todayStartUtc = DateTime.UtcNow.Date;
            var last30DaysUtc = DateTime.UtcNow.AddDays(-30);
            var last7DaysUtc = DateTime.UtcNow.AddDays(-6).Date; // includes today = 7 days total

            // Single query covering the widest range we need (30 days); today's
            // and 7-day figures are filtered from the same in-memory list below
            // rather than hitting the database three separate times.
            var orders = await _unitOfWork.GetOrdersForAnalyticsAsync(last30DaysUtc);

            var todayOrders = orders.Where(o => o.CreatedAt >= todayStartUtc).ToList();
            var last7DaysOrders = orders.Where(o => o.CreatedAt >= last7DaysUtc).ToList();

            var pendingCount = (await _unitOfWork.Orders.FindAsync(o => o.Status == OrderStatus.Pending)).Count();

            var vm = new DashboardViewModel
            {
                RevenueToday = todayOrders.Sum(o => o.Total),
                OrdersToday = todayOrders.Count,
                Revenue30Days = orders.Sum(o => o.Total),
                Orders30Days = orders.Count,
                PendingOrdersCount = pendingCount,
                RevenueLast7Days = BuildDailyRevenue(last7DaysOrders, last7DaysUtc),
                TopProducts = BuildTopProducts(orders)
            };

            return View("~/Views/Admin/Dashboard/Index.cshtml", vm);
        }

        private static List<DailyRevenuePoint> BuildDailyRevenue(List<Core.Models.Order> orders, DateTime startUtc)
        {
            var points = new List<DailyRevenuePoint>();

            for (int i = 0; i < 7; i++)
            {
                var day = startUtc.AddDays(i);
                var dayRevenue = orders
                    .Where(o => o.CreatedAt.Date == day.Date)
                    .Sum(o => o.Total);

                points.Add(new DailyRevenuePoint
                {
                    DateLabel = day.ToString("ddd d"), // e.g. "Mon 15"
                    Revenue = dayRevenue
                });
            }

            return points;
        }

        private static List<TopProductViewModel> BuildTopProducts(List<Core.Models.Order> orders)
        {
            return orders
                .SelectMany(o => o.OrderItems)
                .Where(oi => oi.Product != null) // skip combo items with no direct Product link
                .GroupBy(oi => oi.Product!.Name)
                .Select(g => new TopProductViewModel
                {
                    ProductName = g.Key,
                    QuantitySold = g.Sum(oi => oi.Quantity),
                    Revenue = g.Sum(oi => oi.LineTotal)
                })
                .OrderByDescending(p => p.QuantitySold)
                .Take(5)
                .ToList();
        }
    }
}