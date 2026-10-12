using System.ComponentModel.DataAnnotations.Schema;

namespace QBurger.Core.Models
{
    public class BranchProduct
    {
        public int Id { get; set; }
        public int BranchId { get; set; }
        public Branch? Branch { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? PriceOverride { get; set; }

        public bool IsAvailableToday { get; set; } = true;
    }
}