using Bim.Synapta.Ehr.Application.Features.Users.Queries;
using Bim.Synapta.Ehr.Application.Interfaces;
using Bim.Synapta.Ehr.Contracts.DTOs.UserMaster;
using Bim.Synapta.Ehr.Contracts.Specifications;
using Bim.Synapta.Ehr.Domain.Entities.Users;
using MediatR;

namespace Bim.Synapta.Ehr.Application.Features.Users.Handlers.Queries
{
    public class GetUserHandlers :
        IRequestHandler<GetUserByIdQuery, UserMasterDTO?>,
        IRequestHandler<GetAllUsersQuery, List<UserMasterDTO>>
    {
        private readonly IGenericRepository<UserMaster> _repo;
        public GetUserHandlers(IGenericRepository<UserMaster> repo) => _repo = repo;

        public async Task<UserMasterDTO?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _repo.GetByIdAsync(request.Id);
            if (entity == null) return null;
            return new UserMasterDTO
            {
                Id = entity.Id,
                FirstName = entity.FirstName,
                LastName = entity.LastName,
                MiddleName = entity.MiddleName,
                PhotoUrl = entity.PhotoUrl,
                Username = entity.UserName,
                Email = entity.Email
            };
        }

        public async Task<List<UserMasterDTO>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            // reuse specification to project everything
            var spec = new Specification<UserMaster, UserMasterDTO>();
            spec.ApplySelector(u => new UserMasterDTO
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                MiddleName = u.MiddleName,
                PhotoUrl = u.PhotoUrl,
                Username = u.UserName,
                Email = u.Email
            });

            var data = await _repo.ListAsync(spec);
            return data.ToList();
        }
    }
}
