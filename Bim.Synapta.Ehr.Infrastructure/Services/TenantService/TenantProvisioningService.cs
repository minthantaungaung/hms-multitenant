using Bim.Synapta.Ehr.Application.Interfaces;
using Bim.Synapta.Ehr.Contracts.Constants.Enums;
using Bim.Synapta.Ehr.Infrastructure.Persistence.Configurations.DbContexts.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
namespace Bim.Synapta.Ehr.Infrastructure.Services.TenantService
{
    public interface ITenantProvisioningService
    {
        Task ProvisionPendingTenantsAsync(CancellationToken ct = default);
    }

    public class TenantProvisioningService : ITenantProvisioningService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<TenantProvisioningService> _logger;

        public TenantProvisioningService(
            IServiceScopeFactory scopeFactory,
            ILogger<TenantProvisioningService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        public async Task ProvisionPendingTenantsAsync(CancellationToken ct = default)
        {
            using var scope = _scopeFactory.CreateScope();

            var masterDb = scope.ServiceProvider.GetRequiredService<MasterDbContext>();
            var provisioner = scope.ServiceProvider.GetRequiredService<ITenantProvisioner>();

            var tenants = await masterDb.Tenants
                .Where(t => t.TenantStatus == TenantStatus.Pending
                         || t.TenantStatus == TenantStatus.Failed)
                .OrderBy(t => t.CreatedAt)
                .Take(3)
                .ToListAsync(ct);

            foreach (var tenant in tenants)
            {
                try
                {
                    tenant.TenantStatus = TenantStatus.Provisioning;
                    await masterDb.SaveChangesAsync(ct);

                    await provisioner.ProvisionAsync(tenant, ct);

                    tenant.TenantStatus = TenantStatus.Active;
                    tenant.LastError = null;
                    await masterDb.SaveChangesAsync(ct);

                    _logger.LogInformation("Provisioned tenant {TenantId}", tenant.TenantId);
                }
                catch (Exception ex)
                {
                    tenant.TenantStatus = TenantStatus.Failed;
                    tenant.LastError = ex.Message;
                    await masterDb.SaveChangesAsync(ct);

                    _logger.LogError(ex, "Provisioning failed for tenant {TenantId}", tenant.TenantId);
                }
            }
        }
    }
}