using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicCare.Infrastructure.Entities.Core
{
    public class MedicalRecord
    {
        [Key]
        public int RecordId { get; set; }
        public int AppointmentId { get; set; }   // Unique 1-1
        public string? Diagnosis { get; set; }
        public string? Prescription { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Appointment Appointment { get; set; } = null!;
    }
}
