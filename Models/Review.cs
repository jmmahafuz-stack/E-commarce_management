using System;
using System.ComponentModel.DataAnnotations;

namespace EcommerceMVC.Models
{
    public class Review
    {
        public int ReviewId { get; set; }

        // FK NOT NULL
        [Required]
        public int ProductId { get; set; }

        // FK NOT NULL
        [Required]
        public int UserId { get; set; }

        // SQL used CHECK but did not declare NOT NULL; keep nullable if DB allows null,
        // but rating is typically required — choose non-nullable if you enforce it in app.
        [Range(1, 5)]
        public int? Rating { get; set; }

        // SQL allows Comment NULL
        public string? Comment { get; set; }

        // SQL allows CreatedAt NULL — make nullable; set on creation in app if needed
        public DateTime? CreatedAt { get; set; }
    }
}