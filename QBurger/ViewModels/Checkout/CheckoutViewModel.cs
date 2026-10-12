using QBurger.Core.DTOs;
using QBurger.Core.Enums;
using QBurger.Core.Models;
using QBurger.QBurger.Core.DTOs;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace QBurger.ViewModels.Checkout
{
    public class CheckoutViewModel
    {
        // [BindNever]: these are filled by the controller for rendering only. Leaving
        // them bindable let a client post a whole Cart (including UnitPrice) and a
        // Branches list into the model.
        [BindNever]
        public CartDto Cart { get; set; } = new();

        [BindNever]
        public List<Branch> Branches { get; set; } = new();

        [Required]
        [Range(1, int.MaxValue)]
        public int BranchId { get; set; }

        [Required]
        [EnumDataType(typeof(FulfillmentType))]
        public FulfillmentType FulfillmentType { get; set; }

        public int? DeliveryAddressId { get; set; }

        [Required]
        [EnumDataType(typeof(PaymentMethod))]
        public PaymentMethod PaymentMethod { get; set; }

        // Lengths mirror the Order entity's column limits, so over-long input is a
        // validation message instead of a DbUpdateException surfacing as a 500.
        [Required(ErrorMessage = "Please enter your name")]
        [StringLength(150)]
        public string GuestName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your phone number")]
        [Phone]
        [StringLength(20)]
        public string GuestPhone { get; set; } = string.Empty;

        [StringLength(30)]
        public string? PromoCode { get; set; }

        [StringLength(500)]
        public string? SpecialInstructions { get; set; }
    }
}