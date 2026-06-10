using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using HBYS.DataAccess;
using HBYS.Entities;

namespace HBYS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RadiologyController : ControllerBase
    {
        private readonly HbysDbContext _context;
        private readonly string _uploadFolder;

        public RadiologyController(HbysDbContext context)
        {
            _context = context;
            _uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "pacs");
            if (!Directory.Exists(_uploadFolder))
            {
                Directory.CreateDirectory(_uploadFolder);
            }
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadImage([FromForm] int appointmentId, [FromForm] string modality, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { error = "Geçersiz dosya gönderildi." });

            var appointmentExists = await _context.Appointments.AnyAsync(a => a.Id == appointmentId);
            if (!appointmentExists)
                return BadRequest(new { error = "Görüntünün bağlanacağı randevu kaydı bulunamadı." });

            string fileExtension = Path.GetExtension(file.FileName);
            string uniqueFileName = $"{appointmentId}_{Guid.NewGuid()}{fileExtension}";
            string physicalPath = Path.Combine(_uploadFolder, uniqueFileName);

            using (var stream = new FileStream(physicalPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            string webPath = $"/uploads/pacs/{uniqueFileName}";

            var radiologyImage = new RadiologyImage
            {
                AppointmentId = appointmentId,
                FileName = file.FileName,
                FilePath = webPath,
                Modality = modality,
                UploadDate = DateTime.Now
            };

            _context.RadiologyImages.Add(radiologyImage);
            await _context.SaveChangesAsync();

            return Ok(radiologyImage);
        }

        [HttpGet("appointment/{appointmentId}")]
        public async Task<IActionResult> GetImagesByAppointment(int appointmentId)
        {
            var images = await _context.RadiologyImages
                .Where(img => img.AppointmentId == appointmentId)
                .OrderByDescending(img => img.UploadDate)
                .ToListAsync();

            return Ok(images);
        }
    }
}