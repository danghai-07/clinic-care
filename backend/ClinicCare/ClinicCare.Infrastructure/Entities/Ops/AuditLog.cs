using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicCare.Infrastructure.Entities.Ops
{
    public class AuditLog
    {
        [Key]
        public int LogId { get; set; }
        public int? UserId { get; set; }          // có thể null (system)
        public string Action { get; set; } = null!;
        public string TableAffected { get; set; } = null!;
        public int? RecordId { get; set; }
        public string? Details { get; set; }      // JSON
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public Users.User? User { get; set; }
    }
}
