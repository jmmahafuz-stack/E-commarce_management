using System;
using System.ComponentModel.DataAnnotations;

namespace EcommerceMVC.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }

        // FK NOT NULL
        [Required]
        public int OrderId { get; set; }

        // SQL allows PaymentMethod NULL
        public string? PaymentMethod { get; set; }

        // SQL allows PaymentStatus NULL
        public string? PaymentStatus { get; set; }

        // SQL allows PaymentDate NULL
        public DateTime? PaymentDate { get; set; }
    }
}