using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EcommerceMVC.Models
{
    public class Order
    {
        public int OrderId { get; set; }

        // FK NOT NULL in SQL
        [Required]
        public int UserId { get; set; }

        // NOT NULL in SQL
        [Required]
        public DateTime OrderDate { get; set; }

        // SQL allows Status NULL -> make nullable
        public string? Status { get; set; }

        // SQL allows TotalAmount NULL -> make nullable
        public decimal? TotalAmount { get; set; }

        // Shipping address stored with order (optional)
        [MaxLength(500)]
        public string? ShippingAddress { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}