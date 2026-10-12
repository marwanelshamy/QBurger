using QBurger.Core.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QBurger.Core.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required, MaxLength(20)]
        public string OrderNumber { get; set; } = string.Empty;

        public string? ApplicationUserId { get; set; }
        public ApplicationUser? ApplicationUser { get; set; }

        [MaxLength(150)]
        public string? GuestName { get; set; }
        [MaxLength(20)]
        public string? GuestPhone { get; set; }

        public int BranchId { get; set; }
        public Branch? Branch { get; set; }

        public FulfillmentType FulfillmentType { get; set; }

        public int? DeliveryAddressId { get; set; }
        public Address? DeliveryAddress { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal DeliveryFee { get; set; } = 0;

        public PaymentMethod PaymentMethod { get; set; }
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

        [MaxLength(100)]
        public string? PaymentTransactionId { get; set; }

        public int? PromoCodeId { get; set; }
        public PromoCode? PromoCode { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Subtotal { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal DiscountAmount { get; set; } = 0;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Total { get; set; }

        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        [MaxLength(500)]
        public string? SpecialInstructions { get; set; }

        public int LoyaltyPointsEarned { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ConfirmedAt { get; set; }
        public DateTime? CompletedAt { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}