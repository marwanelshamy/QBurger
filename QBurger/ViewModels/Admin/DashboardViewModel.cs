namespace QBurger.ViewModels.Admin
{
    public class DashboardViewModel
    {
        public decimal RevenueToday { get; set; }
        public int OrdersToday { get; set; }

        public decimal Revenue30Days { get; set; }
        public int Orders30Days { get; set; }

        public int PendingOrdersCount { get; set; }

        // For the 7-day trend chart - one point per day, oldest first
        public List<DailyRevenuePoint> RevenueLast7Days { get; set; } = new();

        public List<TopProductViewModel> TopProducts { get; set; } = new();
    }

    public class DailyRevenuePoint
    {
        public string DateLabel { get; set; } = string.Empty; // e.g. "Mon 15"
        public decimal Revenue { get; set; }
    }

    public class TopProductViewModel
    {
        public string ProductName { get; set; } = string.Empty;
        public int QuantitySold { get; set; }
        public decimal Revenue { get; set; }
    }
}