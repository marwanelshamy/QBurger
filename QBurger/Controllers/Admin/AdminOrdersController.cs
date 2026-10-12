using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QBurger.Core.Enums;
using QBurger.Core.Interfaces;
using QBurger.Infrastructure.Services;
using QBurger.Shared.Constants;
using QBurger.ViewModels.Admin;

namespace QBurger.Controllers.Admin
{
    [Authorize(Roles = Roles.SuperAdmin)]
    [Route("Admin/Orders")]
    public class AdminOrdersController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IOrderService _orderService;
        private readonly IInvoiceService _invoiceService;   // <-- add
        public AdminOrdersController(IUnitOfWork unitOfWork, IOrderService orderService , IInvoiceService invoiceService)
        {
            _unitOfWork = unitOfWork;
            _orderService = orderService;
            _invoiceService = invoiceService;   // <-- add
        }

        // GET /Admin/Orders?status=Pending
        [Route("")]
        public async Task<IActionResult> Index(OrderStatus? status)
        {
            var orders = await _unitOfWork.GetOrdersWithDetailsAsync();

            if (status.HasValue)
                orders = orders.Where(o => o.Status == status.Value).ToList();

            var branches = (await _unitOfWork.Branches.GetAllAsync()).ToDictionary(b => b.Id, b => b.Name);

            var vm = orders
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new OrderListItemViewModel
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    CustomerName = !string.IsNullOrEmpty(o.GuestName) ? o.GuestName : (o.ApplicationUser?.FullName ?? "—"),
                    BranchName = branches.TryGetValue(o.BranchId, out var name) ? name : "—",
                    FulfillmentType = o.FulfillmentType,
                    Total = o.Total,
                    Status = o.Status,
                    PaymentStatus = o.PaymentStatus,
                    CreatedAt = o.CreatedAt
                }).ToList();

            ViewBag.SelectedStatus = status;
            return View("~/Views/Admin/Orders/Index.cshtml", vm);
        }

        // GET /Admin/Orders/Details/5
        [Route("Details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var order = await _unitOfWork.GetOrderWithDetailsAsync(id);
            if (order == null)
                return NotFound();

            var branch = await _unitOfWork.Branches.GetByIdAsync(order.BranchId);

            var vm = new OrderDetailViewModel
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                CustomerName = !string.IsNullOrEmpty(order.GuestName) ? order.GuestName : (order.ApplicationUser?.FullName ?? "—"),
                CustomerPhone = !string.IsNullOrEmpty(order.GuestPhone) ? order.GuestPhone : order.ApplicationUser?.PhoneNumber,
                BranchName = branch?.Name ?? "—",
                FulfillmentType = order.FulfillmentType,
                DeliveryAddress = order.DeliveryAddress?.FullAddress,
                PaymentMethod = order.PaymentMethod,
                PaymentStatus = order.PaymentStatus,
                Status = order.Status,
                SpecialInstructions = order.SpecialInstructions,
                Subtotal = order.Subtotal,
                DiscountAmount = order.DiscountAmount,
                DeliveryFee = order.DeliveryFee,
                Total = order.Total,
                CreatedAt = order.CreatedAt,
                Items = order.OrderItems.Select(oi => new OrderItemDetailViewModel
                {
                    ProductName = oi.Product?.Name ?? oi.Combo?.Name ?? "—",
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    LineTotal = oi.LineTotal,
                    Extras = oi.OrderItemExtras.Select(e => e.Extra?.Name ?? "—").ToList(),
                    SpecialInstructions = oi.SpecialInstructions
                }).ToList()
            };

            return View("~/Views/Admin/Orders/Details.cshtml", vm);
        }

        // POST /Admin/Orders/UpdateStatus/5
        [HttpPost("UpdateStatus/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, OrderStatus newStatus)
        {
            var adminUserId = User.Identity?.Name ?? "unknown";
            var success = await _orderService.UpdateOrderStatusAsync(id, newStatus, adminUserId);

            if (!success)
                return NotFound();

            TempData["Success"] = $"Order status updated to {newStatus}.";
            return RedirectToAction(nameof(Details), new { id });
        }


        // GET /Admin/Orders/Invoice/5
        [HttpGet("Invoice/{id:int}")]
        public async Task<IActionResult> DownloadInvoice(int id)
        {
            var order = await _unitOfWork.GetOrderWithDetailsAsync(id);
            if (order == null)
                return NotFound();

            var branch = await _unitOfWork.Branches.GetByIdAsync(order.BranchId);
            var pdfBytes = _invoiceService.GenerateOrderInvoice(order, branch?.Name ?? "Q Burger");

            return File(pdfBytes, "application/pdf", $"Invoice-{order.OrderNumber}.pdf");
        }

    }
}