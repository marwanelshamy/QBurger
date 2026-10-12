using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using QBurger.Core.Enums;
using QBurger.Core.Interfaces;
using QBurger.Core.Models;
using QBurger.ViewModels.Order;

namespace QBurger.Controllers
{
    [Authorize]
    public class MyOrdersController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;

        public MyOrdersController(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        // GET /MyOrders
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null)
                return Challenge();

            var orders = await _unitOfWork.GetOrdersForUserAsync(userId);
            var cutoff = DateTime.UtcNow.AddHours(-24);

            var cards = orders.Select(o => new MyOrderCardViewModel
            {
                OrderNumber = o.OrderNumber,
                Status = o.Status,
                FulfillmentType = o.FulfillmentType,
                BranchName = o.Branch?.Name ?? "—",
                Total = o.Total,
                CreatedAt = o.CreatedAt,
                ItemNames = o.OrderItems.Select(oi => oi.Product?.Name ?? oi.Combo?.Name ?? "—").ToList(),
                IsActive = o.Status != OrderStatus.Completed
                           && o.Status != OrderStatus.Cancelled
                           && o.CreatedAt >= cutoff
            }).ToList();

            var vm = new MyOrdersViewModel
            {
                Active = cards.Where(c => c.IsActive).ToList(),
                Past = cards.Where(c => !c.IsActive).ToList()
            };

            return View(vm);
        }
    }
}