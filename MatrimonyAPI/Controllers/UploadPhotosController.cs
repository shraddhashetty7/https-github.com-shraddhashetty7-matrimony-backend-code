using MatrimonyAPI.Data;
using MatrimonyAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MatrimonyAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UploadPhotosController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public UploadPhotosController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ===============================
        // UPLOAD PHOTOS (2–6 IMAGES)
        // ===============================
        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(30 * 1024 * 1024)] // 6 × 5MB
        public async Task<IActionResult> UploadPhotos([FromForm] UploadPhotoDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (dto.Photos == null || dto.Photos.Count < 2 || dto.Photos.Count > 6)
                return BadRequest("Please upload minimum 2 and maximum 6 photos.");

            // 🔒 Check existing photo count
            int existingCount = await _context.UploadPhotos
                .CountAsync(p => p.UserID == dto.UserId);

            if (existingCount + dto.Photos.Count > 6)
                return BadRequest("Maximum 6 photos allowed per user.");

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };

            // 📁 wwwroot/uploads/{userId}
            var uploadFolder = Path.Combine(
                _env.WebRootPath,
                "uploads",
                dto.UserId.ToString()
            );

            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(uploadFolder);

            var savedPhotos = new List<UploadPhotos>();

            for (int i = 0; i < dto.Photos.Count; i++)
            {
                var file = dto.Photos[i];

                if (file.Length == 0)
                    return BadRequest("One of the files is empty.");

                if (!file.ContentType.StartsWith("image/"))
                    return BadRequest("Only image files are allowed.");

                if (file.Length > 5 * 1024 * 1024)
                    return BadRequest("Each image must be under 5MB.");

                var extension = Path.GetExtension(file.FileName).ToLower();
                if (!allowedExtensions.Contains(extension))
                    return BadRequest("Only JPG, JPEG, PNG formats are allowed.");

                var fileName = $"{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(uploadFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                savedPhotos.Add(new UploadPhotos
                {
                    UserID = dto.UserId,
                    PhotoPath = $"uploads/{dto.UserId}/{fileName}",
                    IsProfilePhoto = (existingCount == 0 && i == 0), // 🔥 first ever photo
                    CreatedDate = DateTime.UtcNow

                });
            }

            _context.UploadPhotos.AddRange(savedPhotos);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Photos uploaded successfully",
                uploaded = savedPhotos.Count
            });
        }

        // ===============================
        // GET USER PHOTOS
        // ===============================
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUserPhotos(int userId)
        {
            var photos = await _context.UploadPhotos
                .Where(p => p.UserID == userId)
                .OrderByDescending(p => p.IsProfilePhoto)
                .ThenByDescending(p => p.CreatedDate)

                .ToListAsync();

            return Ok(photos);
        }

        // ===============================
        // DELETE PHOTO
        // ===============================
        [HttpDelete("{photoId}")]
        public async Task<IActionResult> DeletePhoto(int photoId)
        {
            var photo = await _context.UploadPhotos.FindAsync(photoId);
            if (photo == null)
                return NotFound();

            var fullPath = Path.Combine(_env.WebRootPath, photo.PhotoPath);

            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);

            _context.UploadPhotos.Remove(photo);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Photo deleted successfully" });
        }

        // ===============================
        // SET PROFILE PHOTO
        // ===============================
        [HttpPut("set-profile/{photoId}")]
        public async Task<IActionResult> SetProfilePhoto(int photoId)
        {
            var photo = await _context.UploadPhotos.FindAsync(photoId);
            if (photo == null)
                return NotFound();

            var userPhotos = await _context.UploadPhotos
                .Where(p => p.UserID == photo.UserID)
                .ToListAsync();

            foreach (var p in userPhotos)
                p.IsProfilePhoto = false;

            photo.IsProfilePhoto = true;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Profile photo updated" });
        }
    }
}
