using Bim.Synapta.Ehr.Contracts.DTOs.UserMaster;
using MediatR;

namespace Bim.Synapta.Ehr.Application.Features.Users.Queries
{
    public record GetUserByIdQuery(Guid Id) : IRequest<UserMasterDTO?>;
}
