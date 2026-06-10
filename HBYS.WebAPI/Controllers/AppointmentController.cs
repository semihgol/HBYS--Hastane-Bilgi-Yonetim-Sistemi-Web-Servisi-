using HBYS.DataAccess;
using HBYS.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HBYS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly HbysDbContext _context;

        public AppointmentsController(HbysDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetAppointments()
        {
            try
            {
                var appointments = await _context.Appointments
                    .Include(a => a.Patient)
                    .Include(a => a.Doctor)
                    .Select(a => new
                    {
                        a.Id,
                        a.PatientId,
                        PatientName = a.Patient != null ? a.Patient.FirstName + " " + a.Patient.LastName : "Bilinmeyen Hasta",
                        a.DoctorId,
                        DoctorName = a.Doctor != null ? "Dr. " + a.Doctor.FirstName + " " + a.Doctor.LastName : "Bilinmeyen Doktor",
                        DoctorBranch = a.Doctor != null ? a.Doctor.Branch : "-",
                        a.AppointmentDate,
                        a.Notes
                    })
                    .ToListAsync();

                return Ok(appointments);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { error = "Randevular listelenirken sunucu hatası oluştu: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<Appointment>> PostAppointment(Appointment appointment)
        {
            try
            {
                DateTime checkDate = appointment.AppointmentDate;

                if (checkDate.DayOfWeek == DayOfWeek.Saturday || checkDate.DayOfWeek == DayOfWeek.Sunday)
                {
                    return BadRequest(new { error = "Polikliniklerimiz hafta sonu hizmet vermemektedir. Lütfen hafta içi bir gün seçiniz!" });
                }

                TimeSpan appointmentTime = checkDate.TimeOfDay;
                TimeSpan startShift = new TimeSpan(9, 0, 0);
                TimeSpan endShift = new TimeSpan(17, 0, 0);

                if (appointmentTime < startShift || appointmentTime >= endShift)
                {
                    return BadRequest(new { error = "Hekimlerimizin mesai saatleri 09:00 - 17:00 arasındadır. Lütfen mesai saatleri içinde bir randevu seçiniz!" });
                }

                // 🌟 DOKTORUN ÖZEL ÇALIŞMA GÜNÜ KONTROLÜ 🌟
                var doctor = await _context.Doctors.FindAsync(appointment.DoctorId);
                if (doctor == null)
                {
                    return NotFound(new { error = "Seçilen hekim sistemde bulunamadı." });
                }

                if (!string.IsNullOrEmpty(doctor.AvailableDays))
                {
                    // Randevu alınmak istenen günün İngilizce adını alıyoruz (Örn: Monday)
                    string currentDayName = checkDate.DayOfWeek.ToString();

                    // Doktorun çalışma günleri listesinde bu gün var mı diye bakıyoruz
                    var workingDays = doctor.AvailableDays.Split(',').Select(d => d.Trim());
                    if (!workingDays.Contains(currentDayName))
                    {
                        return BadRequest(new { error = $"{doctor.FirstName} {doctor.LastName} isimli hekimimiz sadece seçili günlerde çalışmaktadır. Lütfen hekimin çalışma takvimine uygun bir gün seçiniz!" });
                    }
                }

                DateTime minTime = checkDate.AddMinutes(-5);
                DateTime maxTime = checkDate.AddMinutes(5);

                bool isDoctorBusy = await _context.Appointments.AnyAsync(a =>
                    a.DoctorId == appointment.DoctorId &&
                    a.AppointmentDate > minTime &&
                    a.AppointmentDate < maxTime);

                if (isDoctorBusy)
                {
                    return BadRequest(new { error = "Bu doktora çok yakın bir saate (5 dakika içinde) başka bir randevu var. Lütfen en az 5 dakika sonrasını seçiniz!" });
                }

                bool isPatientBusy = await _context.Appointments.AnyAsync(a =>
                    a.PatientId == appointment.PatientId &&
                    a.AppointmentDate > minTime &&
                    a.AppointmentDate < maxTime);

                if (isPatientBusy)
                {
                    return BadRequest(new { error = "Bu hastanın 5 dakika içinde başka bir poliklinikte randevusu zaten var!" });
                }

                appointment.Id = 0;

                _context.Appointments.Add(appointment);
                await _context.SaveChangesAsync();
                return Ok(appointment);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { error = "Randevu kaydedilirken sunucu hatası oluştu: " + ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAppointment(int id)
        {
            try
            {
                var appointment = await _context.Appointments.FindAsync(id);
                if (appointment == null) return NotFound(new { error = "Randevu kaydı bulunamadı." });

                _context.Appointments.Remove(appointment);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { error = "Randevu silinirken sunucu hatası oluştu: " + ex.Message });
            }
        }
    }
}