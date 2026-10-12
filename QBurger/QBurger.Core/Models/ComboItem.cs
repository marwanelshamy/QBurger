namespace QBurger.Core.Models
{
    public class ComboItem
    {
        public int Id { get; set; }
        public int ComboId { get; set; }
        public Combo? Combo { get; set; }

        public int? ProductId { get; set; }
        public Product? Product { get; set; }

        public int? CategoryId { get; set; }
        public Category? Category { get; set; }

        public int Quantity { get; set; } = 1;
    }
}