using Bim.Synapta.Ehr.Application.Interfaces;
using Bim.Synapta.Ehr.Contracts.Constants.Enums;
using Bim.Synapta.Ehr.Domain.Entities.Master;
using Bim.Synapta.Ehr.Infrastructure.Persistence.Configurations.DbContexts.Master;
using Medo;
using Microsoft.EntityFrameworkCore;

namespace Bim.Synapta.Ehr.Infrastructure.Repositories
{
    public class TenantRepository : ITenantRepository
    {
        private readonly MasterDbContext _masterDb;

        public TenantRepository(MasterDbContext masterDb)
        {
            _masterDb = masterDb;
        }

        public async Task<Guid> CreateTenantAsync(string name, string orgName, string orgGroupName, CancellationToken cancellationToken = default)
        {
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
            await _masterDb.SaveChangesAsync(cancellationToken);

            return tenant.TenantId;
        }

        public async Task<Tenant?> GetTenantByIdAsync(Guid tenantId, CancellationToken cancellationToken = default)
        {
            return await _masterDb.Tenants
                .FirstOrDefaultAsync(t => t.TenantId == tenantId, cancellationToken);
        }

        public async Task<List<Tenant>> GetAllTenantsAsync(CancellationToken cancellationToken = default)
        {
            return await _masterDb.Tenants
                .OrderBy(t => t.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<Tenant>> GetPendingOrFailedTenantsAsync(int take, CancellationToken cancellationToken = default)
        {
            return await _masterDb.Tenants
                .Where(t => t.TenantStatus == TenantStatus.Pending
                         || t.TenantStatus == TenantStatus.Failed)
                .OrderBy(t => t.CreatedAt)
                .Take(take)
                .ToListAsync(cancellationToken);
        }

        public async Task UpdateTenantStatusAsync(Tenant tenant, CancellationToken cancellationToken = default)
        {
            _masterDb.Tenants.Update(tenant);
            await _masterDb.SaveChangesAsync(cancellationToken);
        }
    }
}

