using Bim.Synapta.Ehr.Domain.Entities.Master;
using MediatR;

namespace Bim.Synapta.Ehr.Application.Features.TenantService.Queries
{
    public record GetTenantByIdQuery(Guid TenantId) : IRequest<Tenant?>;
}

