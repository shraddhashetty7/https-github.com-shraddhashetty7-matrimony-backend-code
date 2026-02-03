using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class UploadPhotos
{
    [Key]
    public int PhotoId { get; set; }

    [Required]
    public int UserID { get; set; }          // FK to Register

    [Required]
    [MaxLength(200)]
    public string PhotoPath { get; set; } = string.Empty; // Stored file path

    public bool IsProfilePhoto { get; set; } = false;     // Optional flag

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    [ForeignKey("UserID")]
    public Register? Register { get; set; }   // Navigation property
}
