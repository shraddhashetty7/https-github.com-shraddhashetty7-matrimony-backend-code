using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MatrimonyAPI.Data;
using MatrimonyAPI.Models;

namespace MatrimonyAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpectationsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ExpectationsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Expectations
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Expectations.ToListAsync();
            return Ok(list);
        }

        // GET: api/Expectations/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var expectation = await _context.Expectations.FindAsync(id);

            if (expectation == null)
                return NotFound();

            return Ok(expectation);
        }

        // ⭐ NEW: GET BY USERID → api/Expectations/user/20
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUserId(int userId)
        {
            var data = await _context.Expectations
                .FirstOrDefaultAsync(x => x.UserID == userId);

            if (data == null)
                return NotFound();

            return Ok(data);
        }

        // POST: api/Expectations
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Expectations model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // 🔒 Prevent duplicate expectation per user
            var exists = await _context.Expectations
                .AnyAsync(x => x.UserID == model.UserID);

            if (exists)
                return BadRequest("Expectations already exist for this user");

            await _context.Expectations.AddAsync(model);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                expectationId = model.ExpectationID,
                message = "Expectations saved successfully"
            });
        }


        // PUT: api/Expectations/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Expectations model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var expectation = await _context.Expectations.FindAsync(id);

            if (expectation == null)
                return NotFound();

            // ✅ Update fields safely (DO NOT overwrite IDs)
            expectation.AgeFrom = model.AgeFrom;
            expectation.AgeTo = model.AgeTo;
            expectation.SalaryFrom = model.SalaryFrom;
            expectation.SalaryTo = model.SalaryTo;
            expectation.MaritalStatus = model.MaritalStatus;
            expectation.ExpectedLanguages = model.ExpectedLanguages;
            expectation.Regions = model.Regions;
            expectation.Professions = model.Professions;
            expectation.Castes = model.Castes;
            expectation.HeightFrom = model.HeightFrom;
            expectation.HeightTo = model.HeightTo;
            expectation.Opinion = model.Opinion;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                expectationId = expectation.ExpectationID,
                message = "Expectations updated successfully"
            });
        }

        // DELETE: api/Expectations/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var expectation = await _context.Expectations.FindAsync(id);

            if (expectation == null)
                return NotFound();

            _context.Expectations.Remove(expectation);
            await _context.SaveChangesAsync();

            return Ok("Deleted successfully");
        }
    }
}
