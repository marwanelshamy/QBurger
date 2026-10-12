namespace QBurger.ViewModels.Admin
{
    public class OfferListItemViewModel
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ProductImageUrl { get; set; }
        public decimal OriginalPrice { get; set; }
        public decimal DiscountedPrice { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? RecurringDays { get; set; }
        public TimeSpan? RecurringStartTime { get; set; }
        public TimeSpan? RecurringEndTime { get; set; }
        public bool IsActive { get; set; }
        public bool IsCurrentlyValid { get; set; }

        public decimal DiscountPercent => OriginalPrice > 0
            ? Math.Round((OriginalPrice - DiscountedPrice) / OriginalPrice * 100)
            : 0;
    }
}