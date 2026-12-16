using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceMVC.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }

        // FK NOT NULL
        [Required]
        [ForeignKey("Order")]
        public int OrderId { get; set; }

        public Order? Order { get; set; }

        // FK NOT NULL
        [Required]
        [ForeignKey("Product")]
        public int ProductId { get; set; }

        public Product? Product { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public decimal Price { get; set; }
    }
}
