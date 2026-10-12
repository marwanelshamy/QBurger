using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using QBurger.Core.DTOs;
using QBurger.Core.Interfaces;
using QBurger.Core.Models;
using QBurger.Shared.Constants;
using QBurger.ViewModels.Checkout;
using QBurger.ViewModels.Order;
using QBurger.Web.ViewModels.Order;

namespace QBurger.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IOrderService _orderService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;

        public CheckoutController(
            ICartService cartService,
            IOrderService orderService,
            IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager)
        {
            _cartService = cartService;
            _orderService = orderService;
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        // GET /Checkout
        public async Task<IActionResult> Index()
        {
            var cart = await _cartService.GetCartAsync();
            if (cart.Items.Count == 0)
                return RedirectToAction("Index", "Cart");

            var branches = (await _unitOfWork.Branches.FindAsync(b => b.IsActive)).ToList();

            var vm = new CheckoutViewModel
            {
                Cart = cart,
                Branches = branches,
                BranchId = cart.BranchId
            };

            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                    vm.GuestName = user.FullName;
            }

            return View(vm);
        }

        // POST /Checkout/PlaceOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("checkout")]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel vm)
        {
            var cart = await _cartService.GetCartAsync();
            if (cart.Items.Count == 0)
                return RedirectToAction("Index", "Cart");

            if (!ModelState.IsValid)
            {
                vm.Cart = cart;
                vm.Branches = (await _unitOfWork.Branches.FindAsync(b => b.IsActive)).ToList();
                return View(nameof(Index), vm);
            }

            string? userId = null;
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                userId = user?.Id;
            }

            var createOrderDto = new CreateOrderDto
            {
                ApplicationUserId = userId,
                GuestName = vm.GuestName,
                GuestPhone = vm.GuestPhone,
                BranchId = vm.BranchId,
                FulfillmentType = vm.FulfillmentType,
                DeliveryAddressId = vm.DeliveryAddressId,
                PaymentMethod = vm.PaymentMethod,
                PromoCode = vm.PromoCode?.Trim().ToUpperInvariant(),
                SpecialInstructions = vm.SpecialInstructions,
                Cart = cart
            };

            OrderResultDto result;
            try
            {
                result = await _orderService.PlaceOrderAsync(createOrderDto);
            }
            catch (InvalidOperationException ex)
            {
                // Rejected server-side validation (unknown/inactive branch, empty cart).
                ModelState.AddModelError(string.Empty, ex.Message);
                vm.Cart = cart;
                vm.Branches = (await _unitOfWork.Branches.FindAsync(b => b.IsActive)).ToList();
                return View(nameof(Index), vm);
            }

            await _cartService.ClearCartAsync();

            return RedirectToAction(nameof(Confirmation), new { orderNumber = result.OrderNumber });
        }

        // GET /Checkout/Confirmation
        public async Task<IActionResult> Confirmation(string orderNumber)
        {
            var order = await _unitOfWork.Orders.FirstOrDefaultAsync(o => o.OrderNumber == orderNumber);
            if (order == null)
                return NotFound();

            if (!CanViewOrder(order))
                return NotFound();

            var vm = new OrderConfirmationViewModel
            {
                OrderNumber = order.OrderNumber,
                Total = order.Total,
                StatusDisplay = order.Status.ToString()
            };

            return View(vm);
        }

        // GET /Checkout/Track/QB-20261003-6730
        [HttpGet("Checkout/Track/{orderNumber}")]
        public async Task<IActionResult> Track(string orderNumber)
        {
            var order = await _unitOfWork.Orders.FirstOrDefaultAsync(o => o.OrderNumber == orderNumber);
            if (order == null)
                return NotFound();

            if (!CanViewOrder(order))
                return NotFound();

            var branch = await _unitOfWork.Branches.GetByIdAsync(order.BranchId);
            var fullOrder = await _unitOfWork.GetOrderWithDetailsAsync(order.Id);

            var vm = new OrderTrackViewModel
            {
                OrderNumber = order.OrderNumber,
                Status = order.Status,
                FulfillmentType = order.FulfillmentType,
                BranchName = branch?.Name ?? "—",
                CreatedAt = order.CreatedAt,
                Total = order.Total,
                ItemNames = fullOrder?.OrderItems.Select(oi => oi.Product?.Name ?? oi.Combo?.Name ?? "—").ToList() ?? new()
            };

            return View("~/Views/Checkout/Track.cshtml", vm);
        }

        // An order that belongs to a registered account is only ever shown to that
        // account (or to staff). Guest orders have no account to check against, so
        // they stay reachable by order number alone — which is why OrderService
        // generates unguessable numbers rather than a 4-digit random.
        private bool CanViewOrder(Order order)
        {
            if (string.IsNullOrEmpty(order.ApplicationUserId))
                return true;

            if (User.IsInRole(Roles.SuperAdmin))
                return true;

            return _userManager.GetUserId(User) == order.ApplicationUserId;
        }
    }
}