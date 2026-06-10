using System;

namespace HBYS.Entities
{
    public class RadiologyImage
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string Modality { get; set; } = string.Empty;
        public DateTime UploadDate { get; set; } = DateTime.Now;
    }
}