using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using QBurger.Core.Interfaces;
using QBurger.Models;
using QBurger.ViewModels.Home;
using QBurger.Web.ViewModels.Menu;

namespace QBurger.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IMenuService _menuService;
        private readonly IUnitOfWork _unitOfWork;

        public HomeController(
            ILogger<HomeController> logger,
            IMenuService menuService,
            IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _menuService = menuService;
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            var branch = await _unitOfWork.Branches.FirstOrDefaultAsync(b => b.IsActive);
            if (branch == null)
                return View(new HomeViewModel());

            var bestSellers = await _menuService.GetBestSellersAsync(branch.Id);

            var vm = new HomeViewModel
            {
                BranchId = branch.Id,
                WhatsAppNumber = branch.WhatsAppNumber ?? string.Empty,
                BestSellers = bestSellers.Select(p => new ProductCardViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    ImageUrl = p.Images.FirstOrDefault(i => i.IsPrimary)?.Url,
                    OriginalPrice = p.Price,
                    EffectivePrice = _menuService.ComputeEffectivePrice(p, branch.Id)
                }).ToList()
            };

            return View(vm);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}