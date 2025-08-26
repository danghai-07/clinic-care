using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicCare.Infrastructure.Entities.Core
{
    public class Feedback
    {
        public int FeedbackId { get; set; }
        public int AppointmentId { get; set; }   // Unique 1-1
        public int Rating { get; set; }          // 1..5 (validate ở fluent)
        public string? Comment { get; set; }
        public DateTime FeedbackDate { get; set; } = DateTime.UtcNow;

        public Appointment Appointment { get; set; } = null!;
    }
}
