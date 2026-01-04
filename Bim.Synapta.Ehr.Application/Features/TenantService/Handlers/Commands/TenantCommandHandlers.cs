using Bim.Synapta.Ehr.Application.Features.TenantService.Commands;
using Bim.Synapta.Ehr.Application.Interfaces;
using Bim.Synapta.Ehr.Contracts.Constants.Enums;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Bim.Synapta.Ehr.Application.Features.TenantService.Handlers.Commands
{
    public class TenantCommandHandlers :
        IRequestHandler<CreateTenantCommand, Guid>,
        IRequestHandler<ProvisionTenantsCommand, bool>
    {
        private readonly ITenantRepository _tenantRepository;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<TenantCommandHandlers> _logger;

        public TenantCommandHandlers(
            ITenantRepository tenantRepository,
            IServiceScopeFactory scopeFactory,
            ILogger<TenantCommandHandlers> logger)
        {
            _tenantRepository = tenantRepository;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        public async Task<Guid> Handle(CreateTenantCommand request, CancellationToken cancellationToken)
        {
            return await _tenantRepository.CreateTenantAsync(
                request.Name,
                request.OrgName,
                request.OrgGroupName,
                cancellationToken);
        }

        public async Task<bool> Handle(ProvisionTenantsCommand request, CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();

            var provisioner = scope.ServiceProvider.GetRequiredService<ITenantProvisioner>();

            var tenants = await _tenantRepository.GetPendingOrFailedTenantsAsync(3, cancellationToken);

            foreach (var tenant in tenants)
            {
                try
                {
                    tenant.TenantStatus = TenantStatus.Provisioning;
                    await _tenantRepository.UpdateTenantStatusAsync(tenant, cancellationToken);

                    await provisioner.ProvisionAsync(tenant, cancellationToken);

                    tenant.TenantStatus = TenantStatus.Active;
                    tenant.LastError = null;
                    await _tenantRepository.UpdateTenantStatusAsync(tenant, cancellationToken);

                    _logger.LogInformation("Provisioned tenant {TenantId}", tenant.TenantId);
                }
                catch (Exception ex)
                {
                    tenant.TenantStatus = TenantStatus.Failed;
                    tenant.LastError = ex.Message;
                    await _tenantRepository.UpdateTenantStatusAsync(tenant, cancellationToken);

                    _logger.LogError(ex, "Provisioning failed for tenant {TenantId}", tenant.TenantId);
                }
            }

            return true;
        }
    }
}

