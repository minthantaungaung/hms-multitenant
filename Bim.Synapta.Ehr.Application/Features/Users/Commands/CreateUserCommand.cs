using MediatR;
using Bim.Synapta.Ehr.Domain.Entities.Users;

namespace Bim.Synapta.Ehr.Application.Features.Users.Commands
{
    public record CreateUserCommand(UserMaster User) : IRequest<Guid>;

}
