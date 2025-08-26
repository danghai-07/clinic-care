using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicCare.Infrastructure.Entities.Users
{
    public class User
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;      // Unique
        public string PasswordHash { get; set; } = null!;
        public string? Phone { get; set; }
        public string? AvatarUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
        public Core.Doctor? Doctor { get; set; }        // 1-1
        public Core.Patient? Patient { get; set; }      // 1-1
        public ICollection<Ops.Notification> Notifications { get; set; } = new List<Ops.Notification>();
    }
}
