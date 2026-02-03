using System.ComponentModel.DataAnnotations;

public class RegisterDto
{
    [Required]
    public string FullName { get; set; } = null!;

    [Required, EmailAddress]
    public string Email { get; set; } = null!;

    [Required, RegularExpression(@"^[0-9]{10}$")]
    public string Phone { get; set; } = null!;

    [Required]
    public string Gender { get; set; } = null!;

    [Required]
    public string WorkLocation { get; set; } = null!;

    [Required]
    public string Caste { get; set; } = null!;

    public string? OtherCaste { get; set; }
}
