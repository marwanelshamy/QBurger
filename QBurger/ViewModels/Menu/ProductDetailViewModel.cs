namespace QBurger.ViewModels.Menu
{
    public class ProductDetailViewModel
    {
        public int Id { get; set; }
        public int BranchId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }

        public decimal OriginalPrice { get; set; }
        public decimal EffectivePrice { get; set; }
        public bool HasDiscount => EffectivePrice < OriginalPrice;

        public List<ExtraViewModel> AvailableExtras { get; set; } = new();
        public double? AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public List<ReviewViewModel> Reviews { get; set; } = new();
    }

    public class ExtraViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
    }

    public class ReviewViewModel
    {
        public string ReviewerName { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}