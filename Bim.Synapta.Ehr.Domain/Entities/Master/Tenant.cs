using Bim.Synapta.Ehr.Contracts.Constants.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bim.Synapta.Ehr.Domain.Entities.Master
{
    public class Tenant
    {
        public Guid TenantId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DbName { get; set; } = string.Empty;
        public string? DbType { get; set; } = string.Empty;
        public string DbConnectionString { get; set; } = string.Empty;
        public string OrgName { get; set; } = string.Empty;
        public string OrgGroupName { get; set; } = string.Empty;
        public TenantStatus TenantStatus { get; set; }
        public string? LastError { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
