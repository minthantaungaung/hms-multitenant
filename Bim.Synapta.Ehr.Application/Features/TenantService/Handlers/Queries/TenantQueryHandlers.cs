using Bim.Synapta.Ehr.Application.Features.TenantService.Queries;
using Bim.Synapta.Ehr.Application.Interfaces;
using Bim.Synapta.Ehr.Domain.Entities.Master;
using MediatR;

namespace Bim.Synapta.Ehr.Application.Features.TenantService.Handlers.Queries
{
    public class TenantQueryHandlers :
        IRequestHandler<GetTenantByIdQuery, Tenant?>,
        IRequestHandler<GetAllTenantsQuery, List<Tenant>>
    {
        private readonly ITenantRepository _tenantRepository;

        public TenantQueryHandlers(ITenantRepository tenantRepository)
        {
            _tenantRepository = tenantRepository;
        }

        public async Task<Tenant?> Handle(GetTenantByIdQuery request, CancellationToken cancellationToken)
        {
            return await _tenantRepository.GetTenantByIdAsync(request.TenantId, cancellationToken);
        }

        public async Task<List<Tenant>> Handle(GetAllTenantsQuery request, CancellationToken cancellationToken)
        {
            return await _tenantRepository.GetAllTenantsAsync(cancellationToken);
        }
    }
}

