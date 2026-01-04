using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using Bim.Synapta.Ehr.Domain.Entities.Master;
using System.Text;
using Bim.Synapta.Ehr.Infrastructure.Persistence.Configurations.DbContexts.Master;

namespace Bim.Synapta.Ehr.Infrastructure.Persistence.Configurations.DbContexts.Emr
{
    public interface ITenantDbContextFactory
    {
        Task<TenantDbContext> CreateAsync(Guid tenantId, CancellationToken ct = default);
    }

    public class TenantDbContextFactory : ITenantDbContextFactory
    {
        private readonly MasterDbContext _masterDb;
        private readonly IMemoryCache _cache;

        public TenantDbContextFactory(MasterDbContext masterDb, IMemoryCache cache)
        {
            _masterDb = masterDb;
            _cache = cache;
        }

        public async Task<TenantDbContext> CreateAsync(Guid tenantId, CancellationToken ct = default)
        {
            // Check cache first
            if (!_cache.TryGetValue(tenantId, out Tenant tenant))
            {
                tenant = await _masterDb.Tenants
                    .AsNoTracking()
                    .FirstOrDefaultAsync(t => t.TenantId == tenantId, ct)
                    ?? throw new Exception($"Tenant {tenantId} not found.");

                // Cache tenant info for 5 minutes
                _cache.Set(tenantId, tenant, TimeSpan.FromMinutes(5));
            }

            var optionsBuilder = new DbContextOptionsBuilder<TenantDbContext>();

            // Configure EF provider dynamically
            switch (tenant.DbType)
            {
                case "SqlServer":
                    optionsBuilder.UseSqlServer(tenant.DbConnectionString);
                    break;
                case "Postgres":
                    optionsBuilder.UseNpgsql(tenant.DbConnectionString);
                    break;
                case "MySQL":
                    //optionsBuilder.UseMySql(tenant.DbConnectionString, ServerVersion.AutoDetect(tenant.ConnectionString));
                    break;
                default:
                    throw new NotSupportedException($"DbType {tenant.DbType} not supported.");
            }

            return new TenantDbContext(optionsBuilder.Options);
        }
    }

}
