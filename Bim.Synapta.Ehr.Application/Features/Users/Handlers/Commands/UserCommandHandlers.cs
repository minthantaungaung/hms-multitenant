using Bim.Synapta.Ehr.Application.Features.Users.Commands;
using Bim.Synapta.Ehr.Application.Interfaces;
using Bim.Synapta.Ehr.Domain.Entities.Users;
using MediatR;

namespace Bim.Synapta.Ehr.Application.Features.Users.Handlers.Commands
{
    public class UserCommandHandlers :
        IRequestHandler<CreateUserCommand, Guid>,
        IRequestHandler<UpdateUserCommand, UserMaster>,
        IRequestHandler<DeleteUserCommand, bool>
    {
        private readonly IGenericRepository<UserMaster> _repo;
        public UserCommandHandlers(IGenericRepository<UserMaster> repo) => _repo = repo;

        public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            await _repo.AddAsync(request.User);
            return request.User.Id;
        }

        public async Task<UserMaster> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _repo.GetByIdAsync(request.Id);
            if (user != null)
            {
                user.FirstName = request.UpdatedUser.FirstName;
                user.LastName = request.UpdatedUser.LastName;
                user.MiddleName = request.UpdatedUser.MiddleName;
                user.UserName = request.UpdatedUser.UserName;
                user.Email = request.UpdatedUser.Email;
                user.PhotoUrl = request.UpdatedUser.PhotoUrl;
                user.UpdatedBy = request.UpdatedBy;
                user.UpdatedDate = DateTimeOffset.UtcNow;
            }
            await _repo.UpdateAsync(user!);
            return user!;
        }

        public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _repo.GetByIdAsync(request.Id);
            if (user != null)
            {
                user.Active = !user.Active;
                user.UpdatedBy = request.UpdatedBy;
                user.UpdatedDate = DateTimeOffset.UtcNow;
            }
            await _repo.UpdateAsync(user!);
            return true;
        }
    }
}
