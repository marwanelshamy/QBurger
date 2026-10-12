using QBurger.Core.Enums;

namespace QBurger.ViewModels.Order
{
    public class MyOrderCardViewModel
    {
        public string OrderNumber { get; set; } = string.Empty;
        public OrderStatus Status { get; set; }
        public FulfillmentType FulfillmentType { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<string> ItemNames { get; set; } = new();
        public bool IsActive { get; set; }

        public int StepIndex => Status switch
        {
            OrderStatus.Pending => 0,
            OrderStatus.Confirmed => 1,
            OrderStatus.Preparing => 2,
            OrderStatus.OutForDelivery => 3,
            OrderStatus.ReadyForPickup => 3,
            OrderStatus.Completed => 4,
            _ => 0
        };
    }

    public class MyOrdersViewModel
    {
        public List<MyOrderCardViewModel> Active { get; set; } = new();
        public List<MyOrderCardViewModel> Past { get; set; } = new();
    }
}