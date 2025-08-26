using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicCare.Infrastructure.Entities.Core
{
    public class Specialization
    {
        public int SpecializationId { get; set; }
        public string Name { get; set; } = null!; // Unique

        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    }
}
