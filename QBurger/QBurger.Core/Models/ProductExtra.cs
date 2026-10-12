namespace QBurger.Core.Models
{
    public class ProductExtra
    {
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        public int ExtraId { get; set; }
        public Extra? Extra { get; set; }
    }
}