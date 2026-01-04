using MediatR;
using Bim.Synapta.Ehr.Domain.Entities.Users;

namespace Bim.Synapta.Ehr.Application.Features.Users.Commands
{
    public record DeleteUserCommand(Guid Id, Guid? UpdatedBy) : IRequest<bool>;
}
