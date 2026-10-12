using QBurger.Core.Enums;

namespace QBurger.ViewModels.Admin
{
    public class OrderListItemViewModel
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;
        public FulfillmentType FulfillmentType { get; set; }
        public decimal Total { get; set; }
        public OrderStatus Status { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}