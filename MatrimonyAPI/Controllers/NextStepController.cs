using MatrimonyAPI.Data;
using MatrimonyAPI.Models.DTOs;
using MatrimonyAPI.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MatrimonyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NextStepController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<NextStepController> _logger;

        public NextStepController(AppDbContext context, ILogger<NextStepController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // ✅ POST: api/NextStep/register
        [HttpPost("register")]
        public async Task<IActionResult> Create([FromBody] RegisterDto dto)
        {
            // 1️⃣ Basic DTO validation
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // 2️⃣ Business rule validation for caste logic
            if (dto.Caste == "Other" && string.IsNullOrWhiteSpace(dto.OtherCaste))
                return BadRequest("Please specify your caste when 'Other' is selected.");

            if (dto.Caste != "Other" && !string.IsNullOrWhiteSpace(dto.OtherCaste))
                return BadRequest("Other caste should only be provided when caste is 'Other'.");

            try
            {
                var entity = new Register
                {
                    FullName = dto.FullName.Trim(),
                    Email = dto.Email.Trim(),
                    Phone = dto.Phone.Trim(),
                    Gender = dto.Gender,
                    WorkLocation = dto.WorkLocation.Trim(),
                    Caste = dto.Caste,
                    OtherCaste = dto.Caste == "Other" ? dto.OtherCaste!.Trim() : null,
                    CreatedDate = DateTime.UtcNow
                };

                _context.Register.Add(entity);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Registration saved successfully",
                    id = entity.Id
                });
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database error while saving registration");

                var errorMessage = dbEx.InnerException?.Message ?? dbEx.Message;
                return StatusCode(500, $"SQL ERROR: {errorMessage}");
            }

            catch (Exception ex)
            {
                return StatusCode(500, $"DB ERROR: {ex.InnerException?.Message ?? ex.Message}");
            }

        }

        // ✅ GET: api/NextStep/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var record = await _context.Register.FindAsync(id);

            if (record == null)
                return NotFound("Record not found.");

            return Ok(record);
        }
    }
}
