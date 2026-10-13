using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QBurger.Core.Interfaces;
using QBurger.Core.Models;
using QBurger.Shared.Constants;
using QBurger.Shared.Extensions;
using QBurger.ViewModels.Admin;

namespace QBurger.Controllers.Admin
{
    [Authorize(Roles = Roles.SuperAdmin)]
    [Route("Admin/PromoCodes")]
    public class AdminPromoCodesController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdminPromoCodesController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [Route("")]
        public async Task<IActionResult> Index()
        {
            var codes = (await _unitOfWork.PromoCodes.GetAllAsync())
                .Select(c => new PromoCodeListItemViewModel
                {
                    Id = c.Id,
                    Code = c.Code,
                    IsPercentage = c.IsPercentage,
                    Value = c.Value,
                    MinOrderAmount = c.MinOrderAmount,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    UsageLimit = c.UsageLimit,
                    TimesUsed = c.TimesUsed,
                    IsActive = c.IsActive,
                    IsCurrentlyValid = c.IsCurrentlyValid
                })
                .OrderByDescending(c => c.IsCurrentlyValid)
                .ThenBy(c => c.Code)
                .ToList();

            return View("~/Views/Admin/PromoCodes/Index.cshtml", codes);
        }

        [HttpGet("Create")]
        public IActionResult Create()
        {
            return View("~/Views/Admin/PromoCodes/Create.cshtml", new PromoCodeFormViewModel());
        }

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PromoCodeFormViewModel vm)
        {
            vm.Code = vm.Code.Trim().ToUpperInvariant();

            var duplicate = await _unitOfWork.PromoCodes.FirstOrDefaultAsync(c => c.Code == vm.Code);
            if (duplicate != null)
                ModelState.AddModelError(nameof(vm.Code), "الكود ده موجود بالفعل.");

            if (!ModelState.IsValid)
                return View("~/Views/Admin/PromoCodes/Create.cshtml", vm);

            var promoCode = new PromoCode
            {
                Code = vm.Code,
                IsPercentage = vm.IsPercentage,
                Value = vm.Value,
                MinOrderAmount = vm.MinOrderAmount,
                MaxDiscountAmount = vm.MaxDiscountAmount,
                StartDate = vm.StartDate.AsUtc(),
                EndDate = vm.EndDate.AsUtc(),
                UsageLimit = vm.UsageLimit,
                IsActive = vm.IsActive
            };

            await _unitOfWork.PromoCodes.AddAsync(promoCode);
            await _unitOfWork.SaveChangesAsync();

            TempData["Success"] = $"تم إنشاء الكود '{promoCode.Code}'.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("Edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var promoCode = await _unitOfWork.PromoCodes.GetByIdAsync(id);
            if (promoCode == null)
                return NotFound();

            var vm = new PromoCodeFormViewModel
            {
                Id = promoCode.Id,
                Code = promoCode.Code,
                IsPercentage = promoCode.IsPercentage,
                Value = promoCode.Value,
                MinOrderAmount = promoCode.MinOrderAmount,
                MaxDiscountAmount = promoCode.MaxDiscountAmount,
                StartDate = promoCode.StartDate,
                EndDate = promoCode.EndDate,
                UsageLimit = promoCode.UsageLimit,
                IsActive = promoCode.IsActive
            };

            return View("~/Views/Admin/PromoCodes/Edit.cshtml", vm);
        }

        [HttpPost("Edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PromoCodeFormViewModel vm)
        {
            if (id != vm.Id)
                return BadRequest();

            vm.Code = vm.Code.Trim().ToUpperInvariant();

            var duplicate = await _unitOfWork.PromoCodes.FirstOrDefaultAsync(c => c.Code == vm.Code && c.Id != vm.Id);
            if (duplicate != null)
                ModelState.AddModelError(nameof(vm.Code), "الكود ده موجود بالفعل.");

            if (!ModelState.IsValid)
                return View("~/Views/Admin/PromoCodes/Edit.cshtml", vm);

            var promoCode = await _unitOfWork.PromoCodes.GetByIdAsync(id);
            if (promoCode == null)
                return NotFound();

            promoCode.Code = vm.Code;
            promoCode.IsPercentage = vm.IsPercentage;
            promoCode.Value = vm.Value;
            promoCode.MinOrderAmount = vm.MinOrderAmount;
            promoCode.MaxDiscountAmount = vm.MaxDiscountAmount;
            promoCode.StartDate = vm.StartDate.AsUtc();
            promoCode.EndDate = vm.EndDate.AsUtc();
            promoCode.UsageLimit = vm.UsageLimit;
            promoCode.IsActive = vm.IsActive;

            _unitOfWork.PromoCodes.Update(promoCode);
            await _unitOfWork.SaveChangesAsync();

            TempData["Success"] = $"تم تحديث الكود '{promoCode.Code}'.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost("Toggle/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int id)
        {
            var promoCode = await _unitOfWork.PromoCodes.GetByIdAsync(id);
            if (promoCode == null)
                return NotFound();

            promoCode.IsActive = !promoCode.IsActive;
            _unitOfWork.PromoCodes.Update(promoCode);
            await _unitOfWork.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost("Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var promoCode = await _unitOfWork.PromoCodes.GetByIdAsync(id);
            if (promoCode == null)
                return NotFound();

            try
            {
                _unitOfWork.PromoCodes.Remove(promoCode);
                await _unitOfWork.SaveChangesAsync();
                TempData["Success"] = $"تم حذف الكود '{promoCode.Code}'.";
            }
            catch (Exception)
            {
                TempData["Error"] = $"مينفعش تحذف '{promoCode.Code}' — مستخدم في أوردرات سابقة. عطّله بدل الحذف.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}