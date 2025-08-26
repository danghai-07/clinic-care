using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicCare.Infrastructure.Entities.Users
{
    public class Role
    {
        public int RoleId { get; set; }
        public string Name { get; set; } = null!; // Unique: Admin, Doctor, Patient

        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}
