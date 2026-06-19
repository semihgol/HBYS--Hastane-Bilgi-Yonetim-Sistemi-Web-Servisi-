using System;

namespace HBYS.Entities.Concrete
{
    public class EmergencyPatient
    {
        public int Id { get; set; }
        public string PatientName { get; set; }
        public string Complaint { get; set; }
        public string TriageZone { get; set; } 
        public int DoctorId { get; set; }
        public DateTime AdmissionTime { get; set; } = DateTime.Now;
        public bool IsProcessed { get; set; } = false; 
    }
}