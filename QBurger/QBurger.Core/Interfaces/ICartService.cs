
using QBurger.QBurger.Core.DTOs;

namespace QBurger.Core.Interfaces
{
    public interface ICartService
    {
        Task<CartDto> GetCartAsync();
        Task AddItemAsync(int productId, int branchId, int quantity, List<int>? extraIds, string? specialInstructions);
        Task RemoveItemAsync(int index);
        Task UpdateQuantityAsync(int index, int quantity);
        Task ClearCartAsync();
    }
}