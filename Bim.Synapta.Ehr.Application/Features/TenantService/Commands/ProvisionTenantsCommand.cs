using MediatR;

namespace Bim.Synapta.Ehr.Application.Features.TenantService.Commands
{
    public record ProvisionTenantsCommand() : IRequest<bool>;
}

