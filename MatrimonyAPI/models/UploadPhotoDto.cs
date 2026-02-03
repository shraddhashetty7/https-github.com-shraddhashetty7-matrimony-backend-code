using System.ComponentModel.DataAnnotations;

public class UploadPhotoDto
{
    [Required]
    public int UserId { get; set; }

    [Required]
    public List<IFormFile> Photos { get; set; } = new(); // Multiple uploads
}
