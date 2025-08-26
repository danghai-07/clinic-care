using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClinicCare.Infrastructure.Enums;

namespace ClinicCare.Infrastructure.Entities.Core
{
    public class Patient
    {
        public int PatientId { get; set; }
        public int UserId { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public Gender Gender { get; set; } = Gender.Unknown;
        public string? Address { get; set; }

        public Users.User User { get; set; } = null!;
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
