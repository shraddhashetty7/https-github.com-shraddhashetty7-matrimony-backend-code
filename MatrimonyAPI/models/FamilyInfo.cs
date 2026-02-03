using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MatrimonyAPI.Models
{
    [Table("FamilyInfo")]
    public class FamilyInfo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FamilyID { get; set; }

        [Required]
        public int UserID { get; set; }

        [Required]
        [StringLength(100)]
        public string FatherName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string FatherHometown { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string FatherProfession { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string MotherName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string MotherHometown { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string MotherProfession { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string CurrentHometown { get; set; } = string.Empty;

        [Required]
        public string LanguagesKnown { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string FamilyValue { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string FamilyStatus { get; set; } = string.Empty;

        // Navigation property
        public List<Sibling> Siblings { get; set; } = new List<Sibling>();
    }
}                                              
