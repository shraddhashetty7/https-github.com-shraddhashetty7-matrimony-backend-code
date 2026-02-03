namespace MatrimonyAPI.Models.Entities
{
    public class Verify
    {
        public int Id { get; set; }          // Primary Key
        public int UserId { get; set; }

        public string AadhaarNumber { get; set; } = string.Empty;
        public string MobileNumber { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;

        public bool DeclarationAccepted { get; set; }
        public string VerificationStatus { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
