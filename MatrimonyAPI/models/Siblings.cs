using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MatrimonyAPI.Models
{
    [Table("Sibling")]
    public class Sibling
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SiblingID { get; set; }

        public int FamilyID { get; set; }

        [ForeignKey("FamilyID")]
        public FamilyInfo FamilyInfo { get; set; } = null!; // Use null-forgiving operator

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Gender { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string MaritalStatus { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Occupation { get; set; } = string.Empty;
    }
}
