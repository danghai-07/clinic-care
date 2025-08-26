using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClinicCare.Infrastructure.Enums;

namespace ClinicCare.Infrastructure.Entities.Core
{
    public class Appointment
    {
        public int AppointmentId { get; set; }
        public int DoctorId { get; set; }
        public int PatientId { get; set; }
        public int ServiceId { get; set; }

        public DateTime AppointmentDate { get; set; } // Ngày
        public TimeSpan StartTime { get; set; }       // Giờ bắt đầu
        public TimeSpan EndTime { get; set; }         // Giờ kết thúc (Start + Duration)
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? Note { get; set; }

        public Doctor Doctor { get; set; } = null!;
        public Patient Patient { get; set; } = null!;
        public Service Service { get; set; } = null!;
        public MedicalRecord? MedicalRecord { get; set; } // 1-1
        public Feedback? Feedback { get; set; }           // 1-1
        public Payments.Payment? Payment { get; set; }    // 1-1
    }
}
