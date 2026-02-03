public class Register
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string WorkLocation { get; set; } = null!;
    public string Gender { get; set; } = null!;
    public string? Caste { get; set; }
    public string? OtherCaste { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}
