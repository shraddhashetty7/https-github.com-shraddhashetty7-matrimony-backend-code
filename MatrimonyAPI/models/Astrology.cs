using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MatrimonyAPI.Models
{
    [Table("AstrologyInfo")]
    public class AstrologyInfo
    {
        [Key]
        public int AstrologyID { get; set; }

        [Required]
        public int UserID { get; set; }

        [StringLength(50)]
        public string? Raasi { get; set; }

        [StringLength(50)]
        public string? Nakshatra { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        public TimeSpan? TimeOfBirth { get; set; }

        [StringLength(100)]
        public string? PlaceOfBirth { get; set; }

        [ForeignKey(nameof(UserID))]
        public Register? Register { get; set; }
    }
}
