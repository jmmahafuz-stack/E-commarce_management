using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceMVC.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        // SQL allows Description NULL
        public string? Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int Quantity { get; set; }

        // SQL allows ImageUrl NULL
        public string? ImageUrl { get; set; }

        // Persist discount percent (0-100) in DB so admin offers survive restarts
        [Range(0, 100)]
        public int? DiscountPercent { get; set; } = null;

        // FK defined NOT NULL in SQL
        [ForeignKey("Category")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid category.")]
        public int CategoryId { get; set; }

        // Navigation can be nullable to avoid initialization issues
        public Category? Category { get; set; }

        // Computed display price, not mapped to DB
        [NotMapped]
        public decimal DisplayPrice => DiscountPercent.HasValue && DiscountPercent.Value > 0
            ? Math.Round(Price * (1 - (DiscountPercent.Value / 100m)), 2)
            : Price;
    }
}
