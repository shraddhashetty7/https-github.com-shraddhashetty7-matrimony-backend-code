using Microsoft.AspNetCore.Mvc;
using MatrimonyAPI.Data;
using MatrimonyAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace MatrimonyAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LifestyleController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LifestyleController(AppDbContext context)
        {
            _context = context;
        }

        // ================= CREATE =================
        [HttpPost]
        public async Task<IActionResult> Create(LifestyleInfo model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _context.LifestyleInfo.AddAsync(model);
            await _context.SaveChangesAsync();

            return Ok(model);
        }

        // ================= GET BY USER =================
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            var data = await _context.LifestyleInfo
                .FirstOrDefaultAsync(x => x.UserID == userId);

            if (data == null)
                return NotFound();

            return Ok(data);
        }

        // ================= UPDATE =================
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, LifestyleInfo model)
        {
            // 🔒 SAFE FIX (no impact on other modules)
            if (id != model.LifestyleID)
                return BadRequest("LifestyleID mismatch");

            var existing = await _context.LifestyleInfo.FindAsync(id);
            if (existing == null)
                return NotFound();

            existing.Height = model.Height;
            existing.Weight = model.Weight;
            existing.Diet = model.Diet;
            existing.Complexion = model.Complexion;
            existing.Physique = model.Physique;
            existing.Disability = model.Disability;
            existing.Smoke = model.Smoke;
            existing.Drink = model.Drink;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        // ================= DELETE =================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _context.LifestyleInfo.FindAsync(id);
            if (data == null)
                return NotFound();

            _context.LifestyleInfo.Remove(data);
            await _context.SaveChangesAsync();

            return Ok("Deleted Successfully");
        }
    }
}
