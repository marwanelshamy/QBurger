using QBurger.Core.Enums;

namespace QBurger.ViewModels.Admin
{
    public class OrderDetailViewModel
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string? CustomerPhone { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public FulfillmentType FulfillmentType { get; set; }
        public string? DeliveryAddress { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public OrderStatus Status { get; set; }
        public string? SpecialInstructions { get; set; }

        public decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal DeliveryFee { get; set; }
        public decimal Total { get; set; }

        public DateTime CreatedAt { get; set; }
        public List<OrderItemDetailViewModel> Items { get; set; } = new();
    }

    public class OrderItemDetailViewModel
    {
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
        public List<string> Extras { get; set; } = new();
        public string? SpecialInstructions { get; set; }
    }
}