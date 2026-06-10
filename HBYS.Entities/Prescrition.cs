using System;

namespace HBYS.Entities
{
    public class Prescription
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }
        public string Diagnosis { get; set; }
        public string Medicines { get; set; }

        public string? RequestedTests { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public Appointment? Appointment { get; set; }
    }
}