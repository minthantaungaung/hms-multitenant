using System.ComponentModel.DataAnnotations;

namespace Bim.Synapta.Ehr.Contracts.DTOs.Tenants
{
    public class CreateTenantDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        public string OrgName { get; set; } = string.Empty;

        public string OrgGroupName { get; set; } = string.Empty;
    }
}

