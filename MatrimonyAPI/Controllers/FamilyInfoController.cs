using MatrimonyAPI.Data;
using MatrimonyAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace MatrimonyAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FamilyInfoController : ControllerBase
    {
        private readonly AppDbContext _context;
        public FamilyInfoController(AppDbContext context) => _context = context;

        [HttpPost]
        public async Task<IActionResult> CreateFamilyInfo(FamilyInfo model)
        {
            _context.FamilyInfos.Add(model);
            await _context.SaveChangesAsync();

            // Assign FamilyID to each sibling
            foreach (var sibling in model.Siblings)
            {
                sibling.FamilyID = model.FamilyID;
            }

            await _context.SaveChangesAsync();

            return Ok(model);
        }


        [HttpGet("{userId}")]
        public async Task<IActionResult> GetFamilyInfo(int userId)
        {
            var familyInfo = await _context.FamilyInfos
                .Include(f => f.Siblings)
                .FirstOrDefaultAsync(f => f.UserID == userId);

            if (familyInfo == null) return NotFound();
            return Ok(familyInfo);
        }
    }
}
