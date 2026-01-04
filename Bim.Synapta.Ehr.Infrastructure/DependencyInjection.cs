using Bim.Synapta.Ehr.Application.Interfaces;
using Bim.Synapta.Ehr.Infrastructure.Persistence.Configurations.DbContexts.Master;
using Bim.Synapta.Ehr.Infrastructure.Persistence.Configurations.DbContexts.Master.BackgroundServices;
using Bim.Synapta.Ehr.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Bim.Synapta.Ehr.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Register MasterDbContext
            services.AddDbContext<MasterDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("MasterDbConnection")));

            // Register Repositories
            services.AddScoped<ITenantRepository, TenantRepository>();

            // Register Background Services
            services.AddScoped<ITenantProvisioner, TenantProvisioner>();

            return services;
        }
    }
}

