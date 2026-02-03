using MatrimonyAPI.Data;
using MatrimonyAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MatrimonyAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SiblingController : ControllerBase
    {
        private readonly AppDbContext _context;
        public SiblingController(AppDbContext context) => _context = context;

        [HttpGet("{familyId}")]
        public async Task<IActionResult> GetSiblings(int familyId)
        {
            var siblings = await _context.Siblings
                .Where(s => s.FamilyID == familyId)
                .ToListAsync();

            return Ok(siblings);
        }

        [HttpPost]
        public async Task<IActionResult> AddSibling([FromBody] Sibling sibling)
        {
            if (sibling == null) return BadRequest();

            _context.Siblings.Add(sibling);
            await _context.SaveChangesAsync();
            return Ok(sibling);
        }
    }
}
