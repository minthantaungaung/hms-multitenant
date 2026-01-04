using Bim.Synapta.Ehr.Application.Features.Users.Queries;
using Bim.Synapta.Ehr.Application.Interfaces;
using Bim.Synapta.Ehr.Contracts.DTOs.UserMaster;
using Bim.Synapta.Ehr.Contracts.Specifications;
using Bim.Synapta.Ehr.Domain.Entities.Users;
using MediatR;

namespace Bim.Synapta.Ehr.Application.Features.Users.Handlers.Queries
{
    public class UserQueryHandlers : IRequestHandler<SearchUsersQuery, object>
    {
        private readonly IGenericRepository<UserMaster> _repo;
        public UserQueryHandlers(IGenericRepository<UserMaster> repo) => _repo = repo;

        public async Task<object> Handle(SearchUsersQuery request, CancellationToken cancellationToken)
        {
            var spec = new Specification<UserMaster, UserMasterDTO>();

            if (request.Criteria != null)
                spec.AddCriteria(request.Criteria);

            if (!string.IsNullOrEmpty(request.Search))
                spec.AddCriteria(u => u.UserName.Contains(request.Search) || u.Email.Contains(request.Search));

            if (request.Sort != null)
            {
                foreach (var s in request.Sort)
                {
                    var param = System.Linq.Expressions.Expression.Parameter(typeof(UserMaster), "x");
                    var prop = System.Linq.Expressions.Expression.PropertyOrField(param, s.Column);
                    var keySelector = System.Linq.Expressions.Expression.Lambda<Func<UserMaster, object>>(System.Linq.Expressions.Expression.Convert(prop, typeof(object)), param);
                    spec.AddOrderBy(keySelector, s.Asc);
                }
            }

            if (request.Filters != null)
            {
                foreach (var f in request.Filters)
                {
                    spec.AddFilter(f);
                }
            }

            spec.ApplySelector(u => new UserMasterDTO
            {
                Id = u.Id,
                FirstName = u.UserName,
                Email = u.Email
            });

            spec.ApplyPaging((request.Page - 1) * request.PageSize, request.PageSize);

            var data = await _repo.ListAsync(spec);
            var total = await _repo.CountAsync(spec);

            return new { Total = total, Page = request.Page, PageSize = request.PageSize, Data = data };
        }
    }
}
