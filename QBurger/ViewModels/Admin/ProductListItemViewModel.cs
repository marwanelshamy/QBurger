namespace QBurger.ViewModels.Admin
{
    public class ProductListItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal EffectivePrice { get; set; }
        public bool HasActiveOffer => EffectivePrice < Price;
        public bool IsAvailable { get; set; }
        public bool IsBestSeller { get; set; }
        public string? ImageUrl { get; set; }
    }
}