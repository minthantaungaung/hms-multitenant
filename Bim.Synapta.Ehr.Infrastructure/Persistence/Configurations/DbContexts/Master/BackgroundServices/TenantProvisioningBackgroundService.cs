using Bim.Synapta.Ehr.Infrastructure.Services.TenantService;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Infrastructure.Persistence.Configurations.DbContexts.Master.BackgroundServices
{
    public sealed class TenantProvisioningBackgroundService : BackgroundService
    {
        private readonly ITenantProvisioningService _provisioningService;
        private readonly ILogger<TenantProvisioningBackgroundService> _logger;

        public TenantProvisioningBackgroundService(
            ITenantProvisioningService provisioningService,
            ILogger<TenantProvisioningBackgroundService> logger)
        {
            _provisioningService = provisioningService;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Tenant provisioning background service started");

            while (!stoppingToken.IsCancellationRequested)
            {
                await _provisioningService.ProvisionPendingTenantsAsync(stoppingToken);
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }
}
