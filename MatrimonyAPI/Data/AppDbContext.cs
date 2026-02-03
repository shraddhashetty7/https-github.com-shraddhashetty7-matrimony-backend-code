using MatrimonyAPI.Models;
using MatrimonyAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;


namespace MatrimonyAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // 🔹 1. Basic Registration
        public DbSet<Register> Register { get; set; }

        // 🔹 2. Education + Career
        public DbSet<EducationCareer> EducationCareer { get; set; }

        // 🔹 3. Family Information
        public DbSet<FamilyInfo> FamilyInfos { get; set; } = null!;

        // 🔹 4. Sibling Information
        public DbSet<Sibling> Siblings { get; set; } = null!;    

        // 🔹 5. Lifestyle Information
        public DbSet<LifestyleInfo> LifestyleInfo { get; set; }

        // 🔹 6. Astrology Information
        public DbSet<AstrologyInfo> AstrologyInfo { get; set; }

        // 🔹 7. Expectations
        public DbSet<Expectations> Expectations { get; set; }

        // 🔹 8. Photos Upload
        public DbSet<UploadPhotos> UploadPhotos { get; set; }

        // 🔹 9. Verification
        public DbSet<Verify> Verifications { get; set; }

        // 🔹 10. Payment Information
        public DbSet<Payment> Payments { get; set; }

    }
}
