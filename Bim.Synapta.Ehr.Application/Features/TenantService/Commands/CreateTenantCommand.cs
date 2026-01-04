using MediatR;

namespace Bim.Synapta.Ehr.Application.Features.TenantService.Commands
{
    public record CreateTenantCommand(
        string Name,
        string OrgName,
        string OrgGroupName
    ) : IRequest<Guid>;
}

