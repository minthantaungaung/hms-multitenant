using System;
using System.ComponentModel.DataAnnotations;

namespace Bim.Synapta.Ehr.Infrastructure.Persistence.Configurations.Audit
{
    public class AuditLog
    {
        [Key]
        public int AuditLogId { get; set; }

        // store user id extracted from claims as string
        public string? UserId { get; set; }

        public string TableName { get; set; } = string.Empty;
        public string Data { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string PrimaryKey { get; set; } = string.Empty;

        public DateTime Timestamp { get; set; }
    }
}
