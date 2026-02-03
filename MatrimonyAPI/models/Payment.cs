using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MatrimonyAPI.Models
{
    public class Payment
    {
        [Key]
        public int PaymentID { get; set; }

        [Required]
        public int UserID { get; set; }

        // 💳 Payment Details
        [Required]
        [MaxLength(100)]
        public string UPI_ID { get; set; } = string.Empty;  // User’s entered UPI ID

        [MaxLength(200)]
        public string? QRCodePath { get; set; }  // Path or URL for stored QR image

        [Required]
        [MaxLength(100)]
        public string TransactionID { get; set; } = string.Empty;  // Transaction reference

        // 🛒 Payment Product / Plan
        [MaxLength(100)]
        public string Product { get; set; } = "Profile Activation";

        [Column(TypeName = "decimal(10,2)")]
        public decimal Subtotal { get; set; } = 1000.00m;

        [Column(TypeName = "decimal(10,2)")]
        public decimal GST { get; set; } = 180.00m;

        // Computed Column — not updated directly
        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalAmount { get; set; }


        // 📊 Payment Tracking
        [MaxLength(20)]
        public string PaymentStatus { get; set; } = "Pending";  // Pending / Success / Failed

        [MaxLength(50)]
        public string PaymentMethod { get; set; } = "UPI";  // UPI / Card / NetBanking

        public DateTime PaymentDate { get; set; } = DateTime.Now;

        // 🔗 Navigation property (link to Register)
        [ForeignKey("UserID")]
        public Register? Register { get; set; }
    }
}