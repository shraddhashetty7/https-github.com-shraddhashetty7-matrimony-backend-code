using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MatrimonyAPI.Models
{
    public class LifestyleInfo
    {
        [Key]
        public int LifestyleID { get; set; }

        [Required]
        [ForeignKey("Register")]
        public int UserID { get; set; }

        // Physical Attributes
        [MaxLength(10)]
        public string? Height { get; set; }

        [MaxLength(10)]
        public string? Weight { get; set; }

        [MaxLength(50)]
        public string? Diet { get; set; }

        [MaxLength(50)]
        public string? Complexion { get; set; }

        [MaxLength(50)]
        public string? Physique { get; set; }

        // 🔹 MATCH ANGULAR
        [MaxLength(10)]
        public string? Disability { get; set; }

        // Lifestyle Habits
        [MaxLength(50)]
        public string? Smoke { get; set; }

        [MaxLength(50)]
        public string? Drink { get; set; }

        // Navigation Property
        public Register? Register { get; set; }
    }
}
