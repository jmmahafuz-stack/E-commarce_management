using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EcommerceMVC.Models
{
    public class CheckoutViewModel
    {
        // Cart items shown for review (populated from session in controller)
        public List<CartItem> CartItems { get; set; } = new();

        [Required, MaxLength(500)]
        [Display(Name = "Shipping Address")]
        public string ShippingAddress { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; } = "Cash On Delivery";

        // Calculated total (controller sets)
        public decimal TotalAmount { get; set; }
    }
}
