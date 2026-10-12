using Microsoft.AspNetCore.Mvc;
using QBurger.Core.Interfaces;

namespace QBurger.Web.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        // GET /Cart
        public async Task<IActionResult> Index()
        {
            var cart = await _cartService.GetCartAsync();
            return View(cart);
        }

        // Quantity/notes are client-supplied, so they are clamped here rather than
        // trusted: an unbounded quantity overflows the line total and an unbounded
        // note exceeds the OrderItem column on checkout.
        private const int MaxQuantityPerItem = 50;
        private const int MaxInstructionsLength = 500;

        // POST /Cart/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productId, int branchId, int quantity, List<int>? extraIds, string? specialInstructions)
        {
            quantity = Math.Clamp(quantity, 1, MaxQuantityPerItem);

            if (specialInstructions?.Length > MaxInstructionsLength)
                specialInstructions = specialInstructions[..MaxInstructionsLength];

            try
            {
                await _cartService.AddItemAsync(productId, branchId, quantity, extraIds, specialInstructions);
                TempData["Success"] = "Item added to cart.";
            }
            catch (KeyNotFoundException)
            {
                TempData["Error"] = "That item is no longer available.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // POST /Cart/Remove
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int index)
        {
            await _cartService.RemoveItemAsync(index);
            return RedirectToAction(nameof(Index));
        }

        // POST /Cart/UpdateQuantity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(int index, int quantity)
        {
            if (quantity > 0)
                await _cartService.UpdateQuantityAsync(index, Math.Min(quantity, MaxQuantityPerItem));
            else
                await _cartService.RemoveItemAsync(index); // quantity 0 = remove

            return RedirectToAction(nameof(Index));
        }

        // POST /Cart/Clear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Clear()
        {
            await _cartService.ClearCartAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}