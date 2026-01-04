using Bim.Synapta.Ehr.Domain.Entities.Master;
using MediatR;

namespace Bim.Synapta.Ehr.Application.Features.TenantService.Queries
{
    public record GetAllTenantsQuery() : IRequest<List<Tenant>>;
}

