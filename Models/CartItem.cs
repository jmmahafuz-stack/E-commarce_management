using System.ComponentModel.DataAnnotations;

namespace EcommerceMVC.Models
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Qty { get; set; }

        public decimal Total => Price * Qty;
    }
}
