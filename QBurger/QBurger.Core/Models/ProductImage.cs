using System.ComponentModel.DataAnnotations;

namespace QBurger.Core.Models
{
    public class ProductImage
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        [Required, MaxLength(500)]
        public string Url { get; set; } = string.Empty;

        public bool IsPrimary { get; set; } = true;
        public int DisplayOrder { get; set; }
    }
}