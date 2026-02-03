using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MatrimonyAPI.Models
{
    [Table("EducationCareer")]
    public class EducationCareer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        // 🎓 Education
        public string? EducationLevel { get; set; }
        public string? EducationDetails { get; set; }

        // 💼 Job
        public string? Designation { get; set; }
        public string? Organization { get; set; }

        public int? TotalExperience { get; set; }
        public int? RelevantExperience { get; set; }
        public int? AnnualIncome { get; set; }

        public string? JobLocation { get; set; }

        // 🏢 Business
        public string? BusinessName { get; set; }
        public string? BusinessType { get; set; }
        public string? KeyDesignation { get; set; }

        // 🔗 Navigation (OPTIONAL)
        [ForeignKey(nameof(UserId))]
        public Register? Register { get; set; }
    }
}
