using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QBurger.Core.Interfaces;
using QBurger.Core.Models;
using QBurger.Shared.Constants;
using QBurger.ViewModels.Admin;

namespace QBurger.Controllers.Admin
{
    [Authorize(Roles = Roles.SuperAdmin)]
    [Route("Admin/Menu")]
    public class AdminMenuController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMenuService _menuService;
        private readonly IImageUploadService _imageUploadService;

        private const int PreviewBranchId = 1;

        public AdminMenuController(IUnitOfWork unitOfWork, IMenuService menuService, IImageUploadService imageUploadService)
        {
            _unitOfWork = unitOfWork;
            _menuService = menuService;
            _imageUploadService = imageUploadService;
        }

        // GET /Admin/Menu
        [Route("")]
        public async Task<IActionResult> Index()
        {
            var products = await _unitOfWork.GetProductsWithImagesAsync();
            var categories = (await _unitOfWork.Categories.GetAllAsync())
                .ToDictionary(c => c.Id, c => c.Name);

            var vm = products.Select(p => new ProductListItemViewModel
            {
                Id = p.Id,
                Name = p.Name,
                CategoryName = categories.TryGetValue(p.CategoryId, out var name) ? name : "—",
                Price = p.Price,
                EffectivePrice = _menuService.ComputeEffectivePrice(p, PreviewBranchId),
                IsAvailable = p.IsAvailable,
                IsBestSeller = p.IsBestSeller,
                ImageUrl = p.Images.FirstOrDefault(i => i.IsPrimary)?.Url
            }).OrderBy(p => p.CategoryName).ThenBy(p => p.Name).ToList();

            return View("~/Views/Admin/Menu/Index.cshtml", vm);
        }

        // GET /Admin/Menu/Create
        [HttpGet("Create")]
        public async Task<IActionResult> Create()
        {
            var vm = new ProductFormViewModel
            {
                CategoryOptions = await GetCategoryOptionsAsync()
            };
            return View("~/Views/Admin/Menu/Create.cshtml", vm);
        }

        // POST /Admin/Menu/Create
        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductFormViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.CategoryOptions = await GetCategoryOptionsAsync();
                return View("~/Views/Admin/Menu/Create.cshtml", vm);
            }

            var product = new Product
            {
                Name = vm.Name,
                NameAr = vm.NameAr,
                Description = vm.Description,
                DescriptionAr = vm.DescriptionAr,
                Price = vm.Price,
                CategoryId = vm.CategoryId,
                IsAvailable = vm.IsAvailable,
                IsBestSeller = vm.IsBestSeller
            };

            string? imageUrl = vm.ImageUrl;

            if (vm.ImageFile != null && vm.ImageFile.Length > 0)
            {
                try
                {
                    imageUrl = await _imageUploadService.UploadImageAsync(vm.ImageFile, "products");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    vm.CategoryOptions = await GetCategoryOptionsAsync();
                    return View("~/Views/Admin/Menu/Create.cshtml", vm);
                }
            }

            if (!string.IsNullOrWhiteSpace(imageUrl))
            {
                product.Images.Add(new ProductImage { Url = imageUrl, IsPrimary = true });
            }

            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();

            TempData["Success"] = $"'{product.Name}' was created.";
            return RedirectToAction(nameof(Index));
        }

        // GET /Admin/Menu/Edit/5
        [HttpGet("Edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
                return NotFound();

            var vm = new ProductFormViewModel
            {
                Id = product.Id,
                Name = product.Name,
                NameAr = product.NameAr,
                Description = product.Description,
                DescriptionAr = product.DescriptionAr,
                Price = product.Price,
                CategoryId = product.CategoryId,
                IsAvailable = product.IsAvailable,
                IsBestSeller = product.IsBestSeller,
                ImageUrl = product.Images.FirstOrDefault(i => i.IsPrimary)?.Url,   // <-- add this line
                CategoryOptions = await GetCategoryOptionsAsync()
            };
            return View("~/Views/Admin/Menu/Edit.cshtml", vm);
        }

        // POST /Admin/Menu/Edit/5
        [HttpPost("Edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductFormViewModel vm)
        {
            if (id != vm.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                vm.CategoryOptions = await GetCategoryOptionsAsync();
                return View("~/Views/Admin/Menu/Edit.cshtml", vm);
            }

            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
                return NotFound();

            product.Name = vm.Name;
            product.NameAr = vm.NameAr;
            product.Description = vm.Description;
            product.DescriptionAr = vm.DescriptionAr;
            product.Price = vm.Price;
            product.CategoryId = vm.CategoryId;
            product.IsAvailable = vm.IsAvailable;
            product.IsBestSeller = vm.IsBestSeller;
            product.UpdatedAt = DateTime.UtcNow;

            if (vm.ImageFile != null && vm.ImageFile.Length > 0)
            {
                try
                {
                    var newImageUrl = await _imageUploadService.UploadImageAsync(vm.ImageFile, "products");

                    var existingPrimary = product.Images.FirstOrDefault(i => i.IsPrimary);
                    if (existingPrimary != null)
                        existingPrimary.Url = newImageUrl;
                    else
                        product.Images.Add(new ProductImage { Url = newImageUrl, IsPrimary = true });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    vm.CategoryOptions = await GetCategoryOptionsAsync();
                    return View("~/Views/Admin/Menu/Edit.cshtml", vm);
                }
            }

            _unitOfWork.Products.Update(product);
            await _unitOfWork.SaveChangesAsync();

            TempData["Success"] = $"'{product.Name}' was updated.";
            return RedirectToAction(nameof(Index));
        }

        // POST /Admin/Menu/ToggleAvailability/5
        [HttpPost("ToggleAvailability/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleAvailability(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
                return NotFound();

            product.IsAvailable = !product.IsAvailable;
            _unitOfWork.Products.Update(product);
            await _unitOfWork.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // POST /Admin/Menu/Delete/5
        [HttpPost("Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
                return NotFound();

            _unitOfWork.Products.Remove(product);
            await _unitOfWork.SaveChangesAsync();

            TempData["Success"] = $"'{product.Name}' was deleted.";
            return RedirectToAction(nameof(Index));
        }

        // GET /Admin/Menu/ManageExtras/5
        [HttpGet("ManageExtras/{id:int}")]
        public async Task<IActionResult> ManageExtras(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
                return NotFound();

            var allExtras = (await _unitOfWork.Extras.GetAllAsync()).OrderBy(e => e.Name).ToList();
            var linkedExtraIds = (await _unitOfWork.GetProductExtraIdsAsync(id)).ToHashSet();

            var vm = new ManageProductExtrasViewModel
            {
                ProductId = product.Id,
                ProductName = product.Name,
                AllExtras = allExtras.Select(e => new ExtraCheckboxItem
                {
                    ExtraId = e.Id,
                    Name = e.Name,
                    Price = e.Price,
                    IsLinked = linkedExtraIds.Contains(e.Id)
                }).ToList()
            };

            return View("~/Views/Admin/Menu/ManageExtras.cshtml", vm);
        }

        // POST /Admin/Menu/ManageExtras/5
        [HttpPost("ManageExtras/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ManageExtras(int id, List<int> selectedExtraIds)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null)
                return NotFound();

            await _unitOfWork.SetProductExtrasAsync(id, selectedExtraIds ?? new List<int>());

            TempData["Success"] = $"Extras updated for '{product.Name}'.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<List<SelectListItem>> GetCategoryOptionsAsync()
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();
            return categories
                .OrderBy(c => c.DisplayOrder)
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToList();
        }
    }
}