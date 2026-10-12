namespace QBurger.ViewModels.Admin
{
    public class PromoCodeListItemViewModel
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public bool IsPercentage { get; set; }
        public decimal Value { get; set; }
        public decimal? MinOrderAmount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? UsageLimit { get; set; }
        public int TimesUsed { get; set; }
        public bool IsActive { get; set; }
        public bool IsCurrentlyValid { get; set; }
    }
}