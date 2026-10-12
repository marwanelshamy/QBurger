namespace QBurger.QBurger.Core.DTOs
{
    public class CartItemDto
    {
        public int? ProductId { get; set; }
        public int? ComboId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public List<CartExtraDto> Extras { get; set; } = new();
        public string? SpecialInstructions { get; set; }

        public decimal LineTotal =>
            (UnitPrice + Extras.Sum(e => e.Price)) * Quantity;
    }

    public class CartExtraDto
    {
        public int ExtraId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }

    public class CartDto
    {
        public int BranchId { get; set; }
        public List<CartItemDto> Items { get; set; } = new();

        public decimal Subtotal => Items.Sum(i => i.LineTotal);
        public int TotalItemCount => Items.Sum(i => i.Quantity);
    }
}
