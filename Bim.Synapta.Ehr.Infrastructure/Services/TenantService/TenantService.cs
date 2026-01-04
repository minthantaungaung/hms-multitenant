using Bim.Synapta.Ehr.Contracts.Constants.Enums;
using Bim.Synapta.Ehr.Domain.Entities.Master;
using Bim.Synapta.Ehr.Infrastructure.Persistence.Configurations.DbContexts.Master;
using Medo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Infrastructure.Services.TenantService
{
    public interface ITenantService
    {
        Task<Tenant> CreateTenantAsync(string name, string orgName, string orgGroupName, CancellationToken ct = default);
    }

    public class TenantService : ITenantService
    {
        private readonly MasterDbContext _masterDb;

        public TenantService(MasterDbContext masterDb)
        {
            _masterDb = masterDb;
        }

        public async Task<Tenant> CreateTenantAsync(string name, string orgName, string orgGroupName, CancellationToken ct = default)
        {
            // Generate a new Tenant
            var tenant = new Tenant
            {
                TenantId = Uuid7.NewGuid(),
                Name = name,
                OrgName = orgName,
                OrgGroupName = orgGroupName,
                TenantStatus = TenantStatus.Pending,
                DbName = $"{name.Trim()}_{Guid.NewGuid():N}",
                DbConnectionString = "",
                CreatedAt = DateTime.UtcNow,
                IsActive = false
            };

            _masterDb.Tenants.Add(tenant);
            await _masterDb.SaveChangesAsync(ct);

            return tenant;
        }
    }
}
