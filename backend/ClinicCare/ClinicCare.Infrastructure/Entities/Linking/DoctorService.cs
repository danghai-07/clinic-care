using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicCare.Infrastructure.Entities.Linking
{
    public class DoctorService
    {
        public int DoctorId { get; set; }
        public int ServiceId { get; set; }

        public Core.Doctor Doctor { get; set; } = null!;
        public Core.Service Service { get; set; } = null!;
    }
}
