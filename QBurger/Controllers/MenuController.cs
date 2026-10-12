using Microsoft.AspNetCore.Mvc;
using QBurger.Core.Interfaces;
using QBurger.ViewModels.Menu;
using QBurger.Web.ViewModels.Menu;

namespace QBurger.Web.Controllers
{
    public class MenuController : Controller
    {
        private readonly IMenuService _menuService;
        private readonly IUnitOfWork _unitOfWork;

        public MenuController(IMenuService menuService, IUnitOfWork unitOfWork)
        {
            _menuService = menuService;
            _unitOfWork = unitOfWork;
        }

        // GET /Menu/Details/5?branchId=1
        public async Task<IActionResult> Details(int id, int branchId)
        {
            var product = await _menuService.GetProductDetailsAsync(id, branchId);
            if (product == null)
                return NotFound();

            var approvedReviews = product.Reviews.Where(r => r.IsApproved).ToList();

            var vm = new ProductDetailViewModel
            {
                Id = product.Id,
                BranchId = branchId,
                Name = product.Name,
                Description = product.Description,
                ImageUrl = product.Images.FirstOrDefault(i => i.IsPrimary)?.Url,
                OriginalPrice = product.Price,
                EffectivePrice = _menuService.ComputeEffectivePrice(product, branchId),
                AvailableExtras = product.ProductExtras
                    .Where(pe => pe.Extra != null && pe.Extra.IsAvailable)
                    .Select(pe => new ExtraViewModel
                    {
                        Id = pe.Extra!.Id,
                        Name = pe.Extra.Name,
                        Description = pe.Extra.Description,
                        Price = pe.Extra.Price
                    })
                    .ToList(),
                AverageRating = approvedReviews.Count > 0 ? approvedReviews.Average(r => r.Rating) : null,
                ReviewCount = approvedReviews.Count
            };

            vm.Reviews = approvedReviews
       .OrderByDescending(r => r.CreatedAt)
       .Select(r => new ReviewViewModel
       {
           ReviewerName = r.ApplicationUser?.FullName ?? "Anonymous",
           Rating = r.Rating,
           Comment = r.Comment,
           CreatedAt = r.CreatedAt
       }).ToList();

            return View(vm);
        }
        // GET /Menu?branchId=1
        public async Task<IActionResult> Index(int? branchId)
        {
            // Default to the first active branch if none was picked yet
            // (branch selector UI can come later — this keeps it usable now).
            int resolvedBranchId = branchId ?? (await _unitOfWork.Branches
                .FirstOrDefaultAsync(b => b.IsActive))?.Id ?? 0;

            if (resolvedBranchId == 0)
            {
                // No active branch exists yet - nothing to show.
                return View(new MenuViewModel());
            }

            var categories = await _menuService.GetMenuByBranchAsync(resolvedBranchId);

            var vm = new MenuViewModel
            {
                BranchId = resolvedBranchId,
                Categories = categories.Select(c => new CategoryMenuViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Products = c.Products
                        .Where(p => p.IsAvailable)
                        .Select(p => new ProductCardViewModel
                        {
                            Id = p.Id,
                            Name = p.Name,
                            Description = p.Description,
                            ImageUrl = p.Images.FirstOrDefault(i => i.IsPrimary)?.Url,
                            OriginalPrice = p.Price,
                            EffectivePrice = _menuService.ComputeEffectivePrice(p, resolvedBranchId)
                        })
                        .ToList()
                }).ToList()
            };



            return View(vm);
        }

        // GET /Menu/Offers?branchId=1
        public async Task<IActionResult> Offers(int? branchId)
        {
            int resolvedBranchId = branchId ?? (await _unitOfWork.Branches
                .FirstOrDefaultAsync(b => b.IsActive))?.Id ?? 0;

            if (resolvedBranchId == 0)
                return View("Index", new MenuViewModel());

            var offerProducts = await _menuService.GetOffersAsync(resolvedBranchId);

            var vm = new MenuViewModel
            {
                BranchId = resolvedBranchId,
                Categories = new List<CategoryMenuViewModel>
        {
            new CategoryMenuViewModel
            {
                Id = 0,
                Name = "🔥 Current Offers",
                Products = offerProducts.Select(p => new ProductCardViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    ImageUrl = p.Images.FirstOrDefault(i => i.IsPrimary)?.Url,
                    OriginalPrice = p.Price,
                    EffectivePrice = _menuService.ComputeEffectivePrice(p, resolvedBranchId)
                }).ToList()
            }
        }
            };

            return View("Index", vm); // reuse the Menu/Index view - no new .cshtml needed
        }
    }
}