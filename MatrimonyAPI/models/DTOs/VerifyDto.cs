namespace MatrimonyAPI.Models.DTOs
{
    public class VerifyDto
    {
        public int UserId { get; set; }
        public string AadhaarNumber { get; set; } = string.Empty;
        public string MobileNumber { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public bool DeclarationAccepted { get; set; }
    }
}
