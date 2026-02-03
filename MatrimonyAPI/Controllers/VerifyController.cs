using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MatrimonyAPI.Data;
using MatrimonyAPI.Models.Entities;
using MatrimonyAPI.Models.DTOs;

namespace MatrimonyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VerifyController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VerifyController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/Verify
        [HttpPost]
        public async Task<IActionResult> CreateVerification(VerifyDto dto)
        {
            if (!dto.DeclarationAccepted)
                return BadRequest("Declaration must be accepted.");

            var verify = new Verify
            {
                UserId = dto.UserId,
                AadhaarNumber = dto.AadhaarNumber,
                MobileNumber = dto.MobileNumber,
                FullName = dto.FullName,
                DeclarationAccepted = dto.DeclarationAccepted,
                VerificationStatus = "Pending"
            };

            _context.Verifications.Add(verify);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Verification submitted successfully" });
        }

        // GET: api/Verify/user/5
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<Verify>> GetByUserId(int userId)
        {
            var result = await _context.Verifications
                .FirstOrDefaultAsync(v => v.UserId == userId);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // GET: api/Verify
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Verify>>> GetAll()
        {
            return Ok(await _context.Verifications.ToListAsync());
        }
    }
}
