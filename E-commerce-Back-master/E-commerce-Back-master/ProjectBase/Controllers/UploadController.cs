using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectBase.Services.IServices;
using System;
using System.IO;
using System.Threading.Tasks;

namespace ProjectBase.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UploadController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;

        public UploadController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [HttpPost("image")]
        public async Task<IActionResult> UploadImage(IFormFile file, [FromQuery] UploadType type = UploadType.Other)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            // Map enum value to folder name
            string subFolder = type switch
            {
                UploadType.Category => "category",
                UploadType.Product => "product",
                UploadType.Brand => "brand",
                UploadType.Banner => "banner",
                _ => "other"
            };

            // Full path: wwwroot/uploads/images/{subFolder}
            var baseFolder = Path.Combine(_env.WebRootPath, "uploads", "images", subFolder);

            // Ensure parent folders exist
            Directory.CreateDirectory(baseFolder);

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(baseFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var fileUrl = $"/uploads/images/{subFolder}/{fileName}";
            return Ok(new { url = fileUrl });
        }
    }

    // Enum definition with specific values
    public enum UploadType
    {
        Product = 1,
        Category = 2,
        Brand = 3,
        Banner = 4,
        Other = 99
    }
}