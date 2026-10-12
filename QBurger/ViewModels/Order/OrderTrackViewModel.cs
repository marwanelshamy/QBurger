using QBurger.Core.Enums;

namespace QBurger.ViewModels.Order
{
    public class OrderTrackViewModel
    {
        public string OrderNumber { get; set; } = string.Empty;
        public OrderStatus Status { get; set; }
        public FulfillmentType FulfillmentType { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public decimal Total { get; set; }
        public List<string> ItemNames { get; set; } = new();

        // 0..4 لتحديد مكان الدراجة على المسار (Cancelled بتتعامل لوحدها في الـ View)
        public int StepIndex
        {
            get
            {
                return Status switch
                {
                    OrderStatus.Pending => 0,
                    OrderStatus.Confirmed => 1,
                    OrderStatus.Preparing => 2,
                    OrderStatus.OutForDelivery => 3,
                    OrderStatus.ReadyForPickup => 3,
                    OrderStatus.Completed => 4,
                    OrderStatus.Cancelled => 0,
                    _ => 0
                };
            }
        }
    }
}