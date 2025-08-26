using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicCare.Infrastructure.Entities.Ops
{
    public class ScheduledJob
    {
        [Key]
        public int JobId { get; set; }
        public string Type { get; set; } = null!;       // AppointmentReminder, PaymentReminder,...
        public string Payload { get; set; } = "{}";     // JSON
        public DateTime ScheduledTime { get; set; }
        public bool IsProcessed { get; set; } = false;
        public DateTime? ProcessedAt { get; set; }
    }
}
