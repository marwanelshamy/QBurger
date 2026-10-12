using System.ComponentModel.DataAnnotations.Schema;

namespace QBurger.Core.Models
{
    public class OrderItemExtra
    {
        public int Id { get; set; }
        public int OrderItemId { get; set; }
        public OrderItem? OrderItem { get; set; }
        public int ExtraId { get; set; }
        public Extra? Extra { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal UnitPrice { get; set; }
    }
}