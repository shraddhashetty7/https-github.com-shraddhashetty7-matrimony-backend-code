using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MatrimonyAPI.Data;
using MatrimonyAPI.Models;

namespace MatrimonyAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AstrologyInfoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AstrologyInfoController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/AstrologyInfo
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AstrologyInfo>>> GetAstrologyInfos()
        {
            return await _context.AstrologyInfo.ToListAsync();
        }

        // GET: api/AstrologyInfo/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AstrologyInfo>> GetAstrologyInfo(int id)
        {
            var astrologyInfo = await _context.AstrologyInfo.FindAsync(id);

            if (astrologyInfo == null)
            {
                return NotFound();
            }

            return astrologyInfo;
        }

        // GET: api/AstrologyInfo/User/3
        [HttpGet("User/{userId}")]
        public async Task<ActionResult<AstrologyInfo>> GetByUserId(int userId)
        {
            var astrologyInfo = await _context.AstrologyInfo
                .FirstOrDefaultAsync(a => a.UserID == userId);

            if (astrologyInfo == null)
            {
                return NotFound();
            }

            return astrologyInfo;
        }

        [HttpPost]
        public async Task<ActionResult<AstrologyInfo>> PostAstrologyInfo(AstrologyInfo astrologyInfo)
        {
            var exists = await _context.AstrologyInfo
                .AnyAsync(a => a.UserID == astrologyInfo.UserID);

            if (exists)
            {
                return BadRequest("Astrology information already exists for this user.");
            }

            _context.AstrologyInfo.Add(astrologyInfo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAstrologyInfo),
                new { id = astrologyInfo.AstrologyID },
                astrologyInfo);
        }

        // PUT: api/AstrologyInfo/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAstrologyInfo(int id, AstrologyInfo astrologyInfo)
        {
            if (id != astrologyInfo.AstrologyID)
            {
                return BadRequest("ID mismatch");
            }

            _context.Entry(astrologyInfo).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AstrologyInfoExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/AstrologyInfo/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAstrologyInfo(int id)
        {
            var astrologyInfo = await _context.AstrologyInfo.FindAsync(id);
            if (astrologyInfo == null)
            {
                return NotFound();
            }

            _context.AstrologyInfo.Remove(astrologyInfo);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AstrologyInfoExists(int id)
        {
            return _context.AstrologyInfo.Any(e => e.AstrologyID == id);
        }
    }
}
