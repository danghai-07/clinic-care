using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicCare.Infrastructure.Entities.Core
{
    public class Service
    {
        public int ServiceId { get; set; }
        public string Name { get; set; } = null!;     // Unique
        public string? Description { get; set; }
        public int DurationInMinutes { get; set; } = 30;
        public decimal Price { get; set; }            // decimal(18,2) mapping

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<Linking.DoctorService> DoctorServices { get; set; } = new List<Linking.DoctorService>();
    }
}
