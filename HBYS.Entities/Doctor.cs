using System;
using System.Collections.Generic;
using System.Text;

namespace HBYS.Entities
{
    public class Doctor
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Branch { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

        public string? Email { get; set; }

        public bool IsActive { get; set; }

        public string? AvailableDays { get; set; }

    }
}
