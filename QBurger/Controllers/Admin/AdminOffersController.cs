using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QBurger.Core.Interfaces;
using QBurger.Core.Models;
using QBurger.Shared.Constants;
using QBurger.Shared.Extensions;
using QBurger.ViewModels.Admin;

namespace QBurger.Controllers.Admin
{
    [Authorize(Roles = Roles.SuperAdmin)]
    [Route("Admin/Offers")]
    public class AdminOffersController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdminOffersController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [Route("")]
        public async Task<IActionResult> Index()
        {
            var offers = (await _unitOfWork.Offers.GetAllAsync()).ToList();
            var products = await _unitOfWork.GetProductsWithImagesAsync();
            var productsDict = products.ToDictionary(p => p.Id, p => p);

            var vm = offers.Select(o =>
            {
                productsDict.TryGetValue(o.ProductId, out var p);
                return new OfferListItemViewModel
                {
                    Id = o.Id,
                    ProductName = p?.Name ?? "—",
                    ProductImageUrl = p?.Images.FirstOrDefault(i => i.IsPrimary)?.Url,
                    OriginalPrice = p?.Price ?? 0,
                    DiscountedPrice = o.DiscountedPrice,
                    StartDate = o.StartDate,
                    EndDate = o.EndDate,
                    RecurringDays = o.RecurringDays,
                    RecurringStartTime = o.RecurringStartTime,
                    RecurringEndTime = o.RecurringEndTime,
                    IsActive = o.IsActive,
                    IsCurrentlyValid = o.IsCurrentlyValid
                };
            })
            .OrderByDescending(o => o.IsCurrentlyValid)
            .ThenBy(o => o.ProductName)
            .ToList();

            return View("~/Views/Admin/Offers/Index.cshtml", vm);
        }

        [HttpGet("Create")]
        public async Task<IActionResult> Create()
        {
            var vm = new OfferFormViewModel
            {
                ProductOptions = await GetProductOptionsAsync()
            };
            return View("~/Views/Admin/Offers/Create.cshtml", vm);
        }

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OfferFormViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.ProductOptions = await GetProductOptionsAsync();
                return View("~/Views/Admin/Offers/Create.cshtml", vm);
            }

            var offer = new Offer
            {
                ProductId = vm.ProductId,
                DiscountedPrice = vm.DiscountedPrice,
                StartDate = vm.StartDate.AsUtc(),
                EndDate = vm.EndDate.AsUtc(),
                RecurringDays = vm.RecurringDays.Any() ? string.Join(",", vm.RecurringDays) : null,
                RecurringStartTime = vm.RecurringStartTime,
                RecurringEndTime = vm.RecurringEndTime,
                IsActive = vm.IsActive
            };

            await _unitOfWork.Offers.AddAsync(offer);
            await _unitOfWork.SaveChangesAsync();

            TempData["Success"] = "تم إنشاء العرض.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("Edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var offer = await _unitOfWork.Offers.GetByIdAsync(id);
            if (offer == null)
                return NotFound();

            var vm = new OfferFormViewModel
            {
                Id = offer.Id,
                ProductId = offer.ProductId,
                DiscountedPrice = offer.DiscountedPrice,
                StartDate = offer.StartDate,
                EndDate = offer.EndDate,
                RecurringDays = string.IsNullOrEmpty(offer.RecurringDays)
                    ? new List<string>()
                    : offer.RecurringDays.Split(',').ToList(),
                RecurringStartTime = offer.RecurringStartTime,
                RecurringEndTime = offer.RecurringEndTime,
                IsActive = offer.IsActive,
                ProductOptions = await GetProductOptionsAsync()
            };

            return View("~/Views/Admin/Offers/Edit.cshtml", vm);
        }

        [HttpPost("Edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, OfferFormViewModel vm)
        {
            if (id != vm.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                vm.ProductOptions = await GetProductOptionsAsync();
                return View("~/Views/Admin/Offers/Edit.cshtml", vm);
            }

            var offer = await _unitOfWork.Offers.GetByIdAsync(id);
            if (offer == null)
                return NotFound();

            offer.ProductId = vm.ProductId;
            offer.DiscountedPrice = vm.DiscountedPrice;
            offer.StartDate = vm.StartDate.AsUtc();
            offer.EndDate = vm.EndDate.AsUtc();
            offer.RecurringDays = vm.RecurringDays.Any() ? string.Join(",", vm.RecurringDays) : null;
            offer.RecurringStartTime = vm.RecurringStartTime;
            offer.RecurringEndTime = vm.RecurringEndTime;
            offer.IsActive = vm.IsActive;

            _unitOfWork.Offers.Update(offer);
            await _unitOfWork.SaveChangesAsync();

            TempData["Success"] = "تم تحديث العرض.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost("Toggle/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int id)
        {
            var offer = await _unitOfWork.Offers.GetByIdAsync(id);
            if (offer == null)
                return NotFound();

            offer.IsActive = !offer.IsActive;
            _unitOfWork.Offers.Update(offer);
            await _unitOfWork.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost("Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var offer = await _unitOfWork.Offers.GetByIdAsync(id);
            if (offer == null)
                return NotFound();

            _unitOfWork.Offers.Remove(offer);
            await _unitOfWork.SaveChangesAsync();

            TempData["Success"] = "تم حذف العرض.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<List<SelectListItem>> GetProductOptionsAsync()
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            return products
                .OrderBy(p => p.Name)
                .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = $"{p.Name} ({p.Price:0.00} ج)" })
                .ToList();
        }
    }
}