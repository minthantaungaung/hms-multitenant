using Bim.Synapta.Ehr.Contracts.Specifications;
using Bim.Synapta.Ehr.Domain.Entities.Users;
using MediatR;
using System.Linq.Expressions;

namespace Bim.Synapta.Ehr.Application.Features.Users.Queries
{
    public record SearchUsersQuery(
            string? Search,
            Expression<Func<UserMaster, bool>>? Criteria,
            List<(string Column, bool Asc)>? Sort,
            List<Filter>? Filters,
            int Page,
            int PageSize
        ) : IRequest<object>;
}
