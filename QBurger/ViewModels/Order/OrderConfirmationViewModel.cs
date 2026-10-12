namespace QBurger.Web.ViewModels.Order
{
    public class OrderConfirmationViewModel
    {
        public string OrderNumber { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public string StatusDisplay { get; set; } = string.Empty;
    }
}