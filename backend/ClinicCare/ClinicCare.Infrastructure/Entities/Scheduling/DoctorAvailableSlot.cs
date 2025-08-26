using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicCare.Infrastructure.Entities.Scheduling
{
    public class DoctorAvailableSlot
    {
        [Key]
        public int SlotId { get; set; }
        public int DoctorId { get; set; }
        public int DayOfWeek { get; set; } // 0..6
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public Core.Doctor Doctor { get; set; } = null!;
    }
}
