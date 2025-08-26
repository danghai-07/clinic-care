using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClinicCare.Infrastructure.Enums;

namespace ClinicCare.Infrastructure.Entities.Core
{
    public class Doctor
    {
        public int DoctorId { get; set; }
        public int UserId { get; set; }
        public int SpecializationId { get; set; }
        public int ExperienceYears { get; set; }
        public Gender Gender { get; set; } = Gender.Unknown;
        public string? Bio { get; set; }

        public Users.User User { get; set; } = null!;
        public Specialization Specialization { get; set; } = null!;
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<Scheduling.DoctorAvailableSlot> AvailableSlots { get; set; } = new List<Scheduling.DoctorAvailableSlot>();
        public ICollection<Scheduling.DoctorSchedule> Schedules { get; set; } = new List<Scheduling.DoctorSchedule>();
        public ICollection<Linking.DoctorService> DoctorServices { get; set; } = new List<Linking.DoctorService>();
    }   
}
