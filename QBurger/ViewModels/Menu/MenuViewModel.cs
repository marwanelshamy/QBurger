namespace QBurger.Web.ViewModels.Menu
{
    public class MenuViewModel
    {
        public int BranchId { get; set; }
        public List<CategoryMenuViewModel> Categories { get; set; } = new();
    }

    public class CategoryMenuViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<ProductCardViewModel> Products { get; set; } = new();
    }

    public class ProductCardViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }

        public decimal OriginalPrice { get; set; }
        public decimal EffectivePrice { get; set; }
        public bool HasDiscount => EffectivePrice < OriginalPrice;
    }
}