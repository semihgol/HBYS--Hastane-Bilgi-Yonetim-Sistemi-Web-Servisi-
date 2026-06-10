using HBYS.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace HBYS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly HbysDbContext _context;

        public DashboardController(HbysDbContext context)
        {
            _context = context;
        }

        // GET: api/dashboard
        [HttpGet]
        public async Task<IActionResult> GetStats()
        {
            try
            {
                // 1. Toplam Kayıtlı Hasta Sayısı
                int totalPatients = await _context.Patients.CountAsync();

                // 2. Aktif Görev Yapan Doktor Sayısı
                int activeDoctors = await _context.Doctors.CountAsync(d => d.IsActive);

                // 3. Bugün Alınan Toplam Randevu Sayısı
                // Sunucu saati ile veritabanındaki randevu gününü karşılaştırıyoruz
                var today = DateTime.Today;
                int todayAppointments = await _context.Appointments
                    .CountAsync(a => a.AppointmentDate.Date == today);

                // Tüm verileri tek bir paket (JSON) halinde front-end'e fırlatıyoruz
                return Ok(new
                {
                    totalPatients,
                    activeDoctors,
                    todayAppointments
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "İstatistikler hesaplanırken sunucu hatası oluştu: " + ex.Message });
            }
        }
    }
}