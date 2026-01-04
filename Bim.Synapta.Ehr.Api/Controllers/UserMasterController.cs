using AutoMapper;
using Bim.Synapta.Ehr.Application.Features.Users.Commands;
using Bim.Synapta.Ehr.Application.Features.Users.Queries;
using Bim.Synapta.Ehr.Contracts.DTOs.UserMaster;
using Bim.Synapta.Ehr.Contracts.Specifications;
using Bim.Synapta.Ehr.Domain.Entities.Users;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace Bim.Synapta.Ehr.Api.Controllers
{
    public class UserMasterController : BaseApiController<
        CreateUserMasterDTO,
        UpdateUserMasterDTO,
        DeleteUserMasterDTO,
        Guid,
        UserMasterDTO?,
        Guid,
        UserMaster,
        bool,
        List<UserMasterDTO>,
        object>
    {
        public UserMasterController(IMediator mediator, IMapper mapper, ILogger<UserMasterController> logger)
            : base(mediator, mapper, logger)
        {
        }

        protected override IRequest<UserMasterDTO?> GetByIdQuery(Guid id)
        {
            return new GetUserByIdQuery(id);
        }

        protected override IRequest<Guid> CreateCommand(object entity)
        {
            return new CreateUserCommand((UserMaster)entity);
        }

        protected override IRequest<UserMaster> UpdateCommand(Guid id, object entity, string updatedBy)
        {
            var user = (UserMaster)entity;
            Guid? updatedByGuid = Guid.TryParse(updatedBy, out var guid) ? guid : null;
            return new UpdateUserCommand(id, user, updatedByGuid);
        }

        protected override IRequest<bool> DeleteCommand(Guid id, string updatedBy)
        {
            Guid? updatedByGuid = Guid.TryParse(updatedBy, out var guid) ? guid : null;
            return new DeleteUserCommand(id, updatedByGuid);
        }

        protected override IRequest<List<UserMasterDTO>> GetAllQuery()
        {
            return new GetAllUsersQuery();
        }

        protected override IRequest<object> SearchQuery(dynamic queryParams)
        {
            string? search = queryParams.Search;
            List<(string Column, bool Asc)>? sort = queryParams.Sort;
            List<Filter>? filters = queryParams.Filters;
            int page = queryParams.Page ?? 1;
            int pageSize = queryParams.PageSize ?? 10;

            return new SearchUsersQuery(
                search,
                null, // Criteria can be built from filters if needed
                sort,
                filters,
                page,
                pageSize
            );
        }

        protected override Type GetCreateType()
        {
            return typeof(UserMaster);
        }

        protected override Type GetUpdateType()
        {
            return typeof(UserMaster);
        }

        protected override (Guid id, object data, string updatedBy) ExtractUpdateInfo(UpdateUserMasterDTO dto)
        {
            return (dto.Id, dto, dto.UpdatedBy);
        }

        protected override (Guid id, string updatedBy) ExtractDeleteInfo(DeleteUserMasterDTO dto)
        {
            return (dto.Id, dto.UpdatedBy);
        }
    }
}
