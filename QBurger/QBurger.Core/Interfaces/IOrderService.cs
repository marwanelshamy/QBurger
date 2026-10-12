using QBurger.Core.DTOs;
using QBurger.Core.Enums;

namespace QBurger.Core.Interfaces
{
    public interface IOrderService
    {
        Task<OrderResultDto> PlaceOrderAsync(CreateOrderDto dto);
        Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus, string adminUserId);
    }
}