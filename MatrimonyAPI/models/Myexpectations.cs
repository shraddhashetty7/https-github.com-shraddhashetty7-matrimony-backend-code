using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MatrimonyAPI.Models
{
    public class Expectations
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ExpectationID { get; set; }

        [Required]
        public int UserID { get; set; }

        public int? AgeFrom { get; set; }
        public int? AgeTo { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? SalaryFrom { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? SalaryTo { get; set; }

        [MaxLength(100)]
        public string? MaritalStatus { get; set; }

        [MaxLength(200)]
        public string? ExpectedLanguages { get; set; }

        [MaxLength(300)]
        public string? Regions { get; set; }

        [MaxLength(300)]
        public string? Professions { get; set; }

        [MaxLength(200)]
        public string? Castes { get; set; }

        [MaxLength(10)]
        public string? HeightFrom { get; set; }

        [MaxLength(10)]
        public string? HeightTo { get; set; }

        public string? Opinion { get; set; }

        [ForeignKey("UserID")]
        public Register? Register { get; set; }
    }
}
