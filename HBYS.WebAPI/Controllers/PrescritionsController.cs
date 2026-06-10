using HBYS.DataAccess;
using HBYS.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace HBYS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrescriptionsController : ControllerBase
    {
        private readonly HbysDbContext _context;

        public PrescriptionsController(HbysDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> PostPrescription(Prescription prescription)
        {
            try
            {
                var exists = await _context.Prescriptions.AnyAsync(p => p.AppointmentId == prescription.AppointmentId);
                if (exists)
                {
                    return BadRequest(new { error = "Bu randevuya ait muayene ve reçete kaydı zaten sisteme girilmiş!" });
                }

                prescription.Id = 0;
                _context.Prescriptions.Add(prescription);
                await _context.SaveChangesAsync();

                return Ok(prescription);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { error = "Reçete kaydedilirken sunucu hatası oluştu: " + ex.Message });
            }
        }

        
        [HttpGet("appointment/{appointmentId}")]
        public async Task<IActionResult> GetPrescriptionByAppointment(int appointmentId)
        {
            var prescription = await _context.Prescriptions
                .FirstOrDefaultAsync(p => p.AppointmentId == appointmentId);

            if (prescription == null) return NotFound();
            return Ok(prescription);
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPrescription(int id, Prescription prescription)
        {
            if (id != prescription.Id)
            {
                return BadRequest(new { error = "ID uyuşmazlığı var." });
            }

            try
            {
                _context.Entry(prescription).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return NoContent(); 
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Prescriptions.Any(p => p.Id == id))
                {
                    return NotFound(new { error = "Güncellenmek istenen reçete kaydı bulunamadı." });
                }
                else { throw; }
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { error = "Reçete güncellenirken sunucu hatası oluştu: " + ex.Message });
            }
        }
    } 
} 