using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QBurger.Core.Interfaces;
using QBurger.Core.Models;
using QBurger.Shared.Constants;
using QBurger.ViewModels.Admin;

namespace QBurger.Controllers.Admin
{
    [Authorize(Roles = Roles.SuperAdmin)]
    [Route("Admin/Extras")]
    public class AdminExtrasController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IImageUploadService _imageUploadService;

        public AdminExtrasController(IUnitOfWork unitOfWork, IImageUploadService imageUploadService)
        {
            _unitOfWork = unitOfWork;
            _imageUploadService = imageUploadService;
        }

        [Route("")]
        public async Task<IActionResult> Index()
        {
            var extras = (await _unitOfWork.Extras.GetAllAsync()).ToList();

            var vm = extras.Select(e => new ExtraListItemViewModel
            {
                Id = e.Id,
                Name = e.Name,
                Price = e.Price,
                IsAvailable = e.IsAvailable,
                ImageUrl = e.ImageUrl
            }).OrderBy(e => e.Name).ToList();

            return View("~/Views/Admin/Extras/Index.cshtml", vm);
        }

        [HttpGet("Create")]
        public IActionResult Create()
        {
            return View("~/Views/Admin/Extras/Create.cshtml", new ExtraFormViewModel());
        }

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ExtraFormViewModel vm)
        {
            if (!ModelState.IsValid)
                return View("~/Views/Admin/Extras/Create.cshtml", vm);

            string? imageUrl = vm.ImageUrl;

            if (vm.ImageFile != null && vm.ImageFile.Length > 0)
            {
                try
                {
                    imageUrl = await _imageUploadService.UploadImageAsync(vm.ImageFile, "extras");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    return View("~/Views/Admin/Extras/Create.cshtml", vm);
                }
            }

            var extra = new Extra
            {
                Name = vm.Name,
                NameAr = vm.NameAr,
                Description = vm.Description,
                Price = vm.Price,
                ImageUrl = imageUrl,
                IsAvailable = vm.IsAvailable
            };

            await _unitOfWork.Extras.AddAsync(extra);
            await _unitOfWork.SaveChangesAsync();

            TempData["Success"] = $"تم إضافة '{extra.Name}'.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("Edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var extra = await _unitOfWork.Extras.GetByIdAsync(id);
            if (extra == null)
                return NotFound();

            var vm = new ExtraFormViewModel
            {
                Id = extra.Id,
                Name = extra.Name,
                NameAr = extra.NameAr,
                Description = extra.Description,
                Price = extra.Price,
                ImageUrl = extra.ImageUrl,
                IsAvailable = extra.IsAvailable
            };

            return View("~/Views/Admin/Extras/Edit.cshtml", vm);
        }

        [HttpPost("Edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ExtraFormViewModel vm)
        {
            if (id != vm.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View("~/Views/Admin/Extras/Edit.cshtml", vm);

            var extra = await _unitOfWork.Extras.GetByIdAsync(id);
            if (extra == null)
                return NotFound();

            if (vm.ImageFile != null && vm.ImageFile.Length > 0)
            {
                try
                {
                    extra.ImageUrl = await _imageUploadService.UploadImageAsync(vm.ImageFile, "extras");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    return View("~/Views/Admin/Extras/Edit.cshtml", vm);
                }
            }
            else if (!string.IsNullOrWhiteSpace(vm.ImageUrl))
            {
                extra.ImageUrl = vm.ImageUrl;
            }

            extra.Name = vm.Name;
            extra.NameAr = vm.NameAr;
            extra.Description = vm.Description;
            extra.Price = vm.Price;
            extra.IsAvailable = vm.IsAvailable;

            _unitOfWork.Extras.Update(extra);
            await _unitOfWork.SaveChangesAsync();

            TempData["Success"] = $"تم تحديث '{extra.Name}'.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost("Toggle/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int id)
        {
            var extra = await _unitOfWork.Extras.GetByIdAsync(id);
            if (extra == null)
                return NotFound();

            extra.IsAvailable = !extra.IsAvailable;
            _unitOfWork.Extras.Update(extra);
            await _unitOfWork.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost("Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var extra = await _unitOfWork.Extras.GetByIdAsync(id);
            if (extra == null)
                return NotFound();

            try
            {
                _unitOfWork.Extras.Remove(extra);
                await _unitOfWork.SaveChangesAsync();
                TempData["Success"] = $"تم حذف '{extra.Name}'.";
            }
            catch (Exception)
            {
                TempData["Error"] = $"مينفعش تحذف '{extra.Name}' — مستخدمة في أوردرات سابقة. عطّلها بدل الحذف.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}