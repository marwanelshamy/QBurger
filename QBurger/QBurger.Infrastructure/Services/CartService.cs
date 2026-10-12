using QBurger.Core.Interfaces;
using QBurger.QBurger.Core.DTOs;
using System.Text.Json;

namespace QBurger.QBurger.Infrastructure.Services
{
    public class CartService : ICartService
    {
        private const string CartSessionKey = "QBurgerCart";

        // The cart lives in server memory (distributed memory cache), so an unbounded
        // item count is a cheap way for one client to consume server RAM.
        private const int MaxCartLines = 50;

        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMenuService _menuService;

        public CartService(IHttpContextAccessor httpContextAccessor, IMenuService menuService)
        {
            _httpContextAccessor = httpContextAccessor;
            _menuService = menuService;
        }

        private ISession Session =>
            _httpContextAccessor.HttpContext?.Session
            ?? throw new InvalidOperationException("Session is not available.");

        public Task<CartDto> GetCartAsync()
        {
            var json = Session.GetString(CartSessionKey);
            if (json == null)
                return Task.FromResult(new CartDto());

            try
            {
                return Task.FromResult(JsonSerializer.Deserialize<CartDto>(json) ?? new CartDto());
            }
            catch (JsonException)
            {
                // A cart left over from an older schema shouldn't 500 every page that
                // renders the cart drawer — drop it and start clean.
                Session.Remove(CartSessionKey);
                return Task.FromResult(new CartDto());
            }
        }

        public async Task AddItemAsync(int productId, int branchId, int quantity, List<int>? extraIds, string? specialInstructions)
        {
            var cart = await GetCartAsync();

            if (cart.Items.Count >= MaxCartLines)
                throw new InvalidOperationException("Your cart is full — please check out or remove an item first.");

            cart.BranchId = branchId;

            var product = await _menuService.GetProductDetailsAsync(productId, branchId);
            if (product == null)
                throw new KeyNotFoundException($"Product {productId} not found.");

            // Always trust the server-calculated effective price, never a client-submitted price.
            var effectivePrice = await _menuService.GetEffectivePriceAsync(productId, branchId);

            var extras = new List<CartExtraDto>();
            if (extraIds != null && extraIds.Count > 0)
            {
                var validExtraIds = product.ProductExtras.Select(pe => pe.ExtraId).ToHashSet();
                foreach (var extraId in extraIds)
                {
                    var productExtra = product.ProductExtras.FirstOrDefault(pe => pe.ExtraId == extraId);
                    if (productExtra?.Extra == null || !validExtraIds.Contains(extraId))
                        continue; // silently skip extras that don't belong to this product

                    extras.Add(new CartExtraDto
                    {
                        ExtraId = extraId,
                        Name = productExtra.Extra.Name,
                        Price = productExtra.Extra.Price
                    });
                }
            }

            cart.Items.Add(new CartItemDto
            {
                ProductId = productId,
                Name = product.Name,
                ImageUrl = product.Images.FirstOrDefault(i => i.IsPrimary)?.Url,
                Quantity = quantity,
                UnitPrice = effectivePrice,
                Extras = extras,
                SpecialInstructions = specialInstructions
            });

            await SaveCartAsync(cart);
        }

        public async Task RemoveItemAsync(int index)
        {
            var cart = await GetCartAsync();
            if (index >= 0 && index < cart.Items.Count)
            {
                cart.Items.RemoveAt(index);
                await SaveCartAsync(cart);
            }
        }

        public async Task UpdateQuantityAsync(int index, int quantity)
        {
            var cart = await GetCartAsync();
            if (index >= 0 && index < cart.Items.Count && quantity > 0)
            {
                cart.Items[index].Quantity = quantity;
                await SaveCartAsync(cart);
            }
        }

        public Task ClearCartAsync()
        {
            Session.Remove(CartSessionKey);
            return Task.CompletedTask;
        }

        private Task SaveCartAsync(CartDto cart)
        {
            Session.SetString(CartSessionKey, JsonSerializer.Serialize(cart));
            return Task.CompletedTask;
        }
    }
}
