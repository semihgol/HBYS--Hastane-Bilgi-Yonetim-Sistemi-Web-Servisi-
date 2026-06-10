using System;
using System.Collections.Generic;
using System.Text;

namespace HBYS.Entities
{
    public class Patient{
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string IdentityNumber { get; set; } = string.Empty;

        public DateTime BirthDate { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Email { get; set; }



    }

   
}

