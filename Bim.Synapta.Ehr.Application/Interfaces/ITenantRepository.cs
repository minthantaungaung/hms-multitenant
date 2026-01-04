using Bim.Synapta.Ehr.Domain.Entities.Master;

namespace Bim.Synapta.Ehr.Application.Interfaces
{
    public interface ITenantRepository
    {
        Task<Guid> CreateTenantAsync(string name, string orgName, string orgGroupName, CancellationToken cancellationToken = default);
        Task<Tenant?> GetTenantByIdAsync(Guid tenantId, CancellationToken cancellationToken = default);
        Task<List<Tenant>> GetAllTenantsAsync(CancellationToken cancellationToken = default);
        Task<List<Tenant>> GetPendingOrFailedTenantsAsync(int take, CancellationToken cancellationToken = default);
        Task UpdateTenantStatusAsync(Tenant tenant, CancellationToken cancellationToken = default);
    }
}

