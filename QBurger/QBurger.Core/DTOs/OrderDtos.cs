using QBurger.Core.Enums;
using QBurger.QBurger.Core.DTOs;

namespace QBurger.Core.DTOs
{
    public class CreateOrderDto
    {
        public string? ApplicationUserId { get; set; } // null = guest checkout
        public string? GuestName { get; set; }
        public string? GuestPhone { get; set; }

        public int BranchId { get; set; }
        public FulfillmentType FulfillmentType { get; set; }
        public int? DeliveryAddressId { get; set; }

        public PaymentMethod PaymentMethod { get; set; }
        public string? PromoCode { get; set; }
        public string? SpecialInstructions { get; set; }

        // Comes straight from the session cart (Step 7)
        public CartDto Cart { get; set; } = new();
    }

    public class OrderResultDto
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public OrderStatus Status { get; set; }
    }
}