
using System.ComponentModel.DataAnnotations.Schema;

namespace QBurger.Core.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order? Order { get; set; }

        public int? ProductId { get; set; }
        public Product? Product { get; set; }

        public int? ComboId { get; set; }
        public Combo? Combo { get; set; }

        public int Quantity { get; set; } = 1;

        [Column(TypeName = "decimal(10,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal LineTotal { get; set; }

        [Column(TypeName = "text")]
        public string? SpecialInstructions { get; set; }

        public ICollection<OrderItemExtra> OrderItemExtras { get; set; } = new List<OrderItemExtra>();
    }
}