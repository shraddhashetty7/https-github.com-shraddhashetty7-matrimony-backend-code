using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MatrimonyAPI.Data;
using MatrimonyAPI.Models;

namespace MatrimonyAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EducationCareerController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EducationCareerController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ CREATE (POST)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EducationCareer model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var exists = await _context.EducationCareer
                .AnyAsync(x => x.UserId == model.UserId);

            if (exists)
                return Conflict("Education & Career already exists for this user");

            _context.EducationCareer.Add(model);
            await _context.SaveChangesAsync();

            return Ok(model);
        }

        // ✅ GET BY USER
        [HttpGet("by-user/{userId}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            var data = await _context.EducationCareer
                .FirstOrDefaultAsync(x => x.UserId == userId);

            if (data == null)
                return NotFound("Education & Career not found");

            return Ok(data);
        }

        // ✅ UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] EducationCareer model)
        {
            if (id != model.Id)
                return BadRequest("ID mismatch");

            var existing = await _context.EducationCareer.FindAsync(id);
            if (existing == null)
                return NotFound();

            // 🎓 Education
            existing.EducationLevel = model.EducationLevel;
            existing.EducationDetails = model.EducationDetails;

            // 💼 Job
            existing.Designation = model.Designation;
            existing.Organization = model.Organization;
            existing.TotalExperience = model.TotalExperience;
            existing.RelevantExperience = model.RelevantExperience;
            existing.AnnualIncome = model.AnnualIncome;
            existing.JobLocation = model.JobLocation;

            // 🏢 Business
            existing.BusinessName = model.BusinessName;
            existing.BusinessType = model.BusinessType;
            existing.KeyDesignation = model.KeyDesignation;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        // ✅ DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _context.EducationCareer.FindAsync(id);
            if (data == null)
                return NotFound();

            _context.EducationCareer.Remove(data);
            await _context.SaveChangesAsync();

            return Ok("Deleted successfully");
        }
    }
}
